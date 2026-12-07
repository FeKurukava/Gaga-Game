import { createServer } from "node:http";
import { createReadStream } from "node:fs";
import { stat } from "node:fs/promises";
import { dirname, extname, resolve, sep } from "node:path";
import { fileURLToPath } from "node:url";
import { DatabaseSync } from "node:sqlite";
import { createBrotliDecompress, createGunzip } from "node:zlib";

const root = dirname(fileURLToPath(import.meta.url));
const db = new DatabaseSync(process.env.RUNWAY_DB ?? resolve(root, "placar.sqlite"));
db.exec(`
  PRAGMA journal_mode = WAL;
  CREATE TABLE IF NOT EXISTS recordes (
    jogador TEXT NOT NULL, fase TEXT NOT NULL, nome TEXT NOT NULL, tempo INTEGER NOT NULL,
    PRIMARY KEY(jogador, fase)
  );
`);
const fases = new Set(["Telephone", "Abracadabra", "PokerFace"]);
const recorde = db.prepare("SELECT tempo FROM recordes WHERE jogador = ? AND fase = ?");
const salvar = db.prepare(`
  INSERT INTO recordes VALUES (?, ?, ?, ?)
  ON CONFLICT(jogador, fase) DO UPDATE SET tempo = excluded.tempo, nome = excluded.nome
  WHERE excluded.tempo > recordes.tempo
`);
const listar = db.prepare("SELECT nome, tempo FROM recordes WHERE fase = ? ORDER BY tempo DESC, nome COLLATE NOCASE LIMIT 50");
const tipos = { ".html": "text/html; charset=utf-8", ".js": "text/javascript", ".css": "text/css",
  ".wasm": "application/wasm", ".json": "application/json", ".png": "image/png", ".jpg": "image/jpeg", ".ico": "image/x-icon" };

function json(res, status, dados) {
  res.writeHead(status, { "Content-Type": "application/json; charset=utf-8", "Cache-Control": "no-store" });
  res.end(JSON.stringify(dados));
}

export async function processarPedido(req, res) {
  try {
const url = new URL(req.url, "http://localhost");
    if (url.pathname === "/api/placar" && req.method === "GET") {
      const fase = url.searchParams.get("fase");
      return fases.has(fase) ? json(res, 200, listar.all(fase)) : json(res, 400, { erro: "Fase inválida." });
    }
    if (url.pathname === "/api/placar" && req.method === "POST") {
      let corpo = "";
      for await (const parte of req) {
        corpo += parte;
        if (corpo.length > 2048) {
          json(res, 413, { erro: "Resultado muito grande." });
          return;
        }
      }
      const { nome, jogador, fase, tempo } = JSON.parse(corpo);
      if (!fases.has(fase) || typeof jogador !== "string" || !/^[a-f0-9]{32}$/.test(jogador)
          || typeof nome !== "string" || !/^[\p{L}\p{N} _.-]{2,24}$/u.test(nome)
          || !Number.isInteger(tempo) || tempo < 0 || tempo > 600000) {
        return json(res, 400, { erro: "Resultado inválido." });
      }
      const alterado = salvar.run(jogador, fase, nome, tempo).changes > 0;
      return json(res, 200, { melhor: recorde.get(jogador, fase).tempo, alterado });
    }
    if (req.method !== "GET") return json(res, 405, { erro: "Método inválido." });

    const jogo = resolve(root, "Game");
    const caminho = url.pathname === "/" ? resolve(root, "index.html")
      : url.pathname.startsWith("/game/") ? resolve(jogo, decodeURIComponent(url.pathname.slice(6))) : "";
    if (caminho !== resolve(root, "index.html") && !caminho.startsWith(jogo + sep)) {
      return json(res, 404, { erro: "Página não encontrada." });
    }
    const arquivo = await stat(caminho).catch(() => null);
    if (!arquivo?.isFile()) return json(res, 404, { erro: "Arquivo não encontrado." });
    const encoding = caminho.endsWith(".br") ? "br" : caminho.endsWith(".gz") ? "gzip" : null;
    const nome = encoding ? caminho.slice(0, caminho.lastIndexOf(".")) : caminho;
    res.setHeader("Content-Type", tipos[extname(nome)] ?? "application/octet-stream");
    const aceitos = (req.headers["accept-encoding"] ?? "").split(",").map(valor => valor.trim());
    const arquivoStream = createReadStream(caminho).on("error", () => res.destroy());
    if (encoding) res.setHeader("Vary", "Accept-Encoding");
    if (encoding && !aceitos.includes(encoding)) {
      const descompactar = encoding === "br" ? createBrotliDecompress() : createGunzip();
      arquivoStream.pipe(descompactar).on("error", () => res.destroy()).pipe(res);
    } else {
      if (encoding) res.setHeader("Content-Encoding", encoding);
      res.setHeader("Content-Length", arquivo.size);
      arquivoStream.pipe(res);
    }
  } catch (erro) {
    console.error(erro);
    if (!res.headersSent) json(res, 400, { erro: "Não foi possível concluir o pedido." });
  }
}
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  createServer(processarPedido).listen(Number(process.env.PORT ?? 8080), process.env.RUNWAY_HOST ?? "0.0.0.0", () => {
  console.log("Gaga’s Runway Flight · porta " + (process.env.PORT ?? 8080));
});
}