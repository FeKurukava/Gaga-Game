mergeInto(LibraryManager.library, {
  RegistrarTempoWeb: function (fase, milissegundos, apelido) {
    var mensagem = {
      tipo: "runway-resultado",
      fase: UTF8ToString(fase),
      milissegundos: milissegundos,
      apelido: UTF8ToString(apelido)
    };
    window.parent.postMessage(mensagem, window.location.origin);
  }
});
