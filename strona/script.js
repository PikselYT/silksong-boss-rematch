// Listy bossów z bossowie.js. Pierwsze widać od razu, reszta (spoilery) czeka pod rozwijanym napisem.
const jezyk = document.documentElement.lang, NA_POCZATKU = 6;
for (const lista of document.querySelectorAll(".lista-bossow")) {
  const czesc = lista.dataset.czesc === "poczatek" ? BOSSOWIE.slice(0, NA_POCZATKU) : BOSSOWIE.slice(NA_POCZATKU);
  lista.append(...czesc.map(b => {
    const li = document.createElement("li"), tlo = document.createElement("span"), img = new Image(480, 300);
    img.loading = "lazy";
    img.alt = "";
    img.src = lista.dataset.img + b.portret;
    tlo.append(img);
    li.append(tlo, b[jezyk]);
    return li;
  }));
}

// Zapamiętuje wybrany język, wspólny dla wszystkich stron modów, i zachowuje miejsce na stronie przy zmianie.
document.querySelectorAll("[data-jezyk]").forEach(a => a.addEventListener("click", () => {
  a.hash = location.hash;
  try { localStorage.setItem("jezyk", a.dataset.jezyk); } catch (e) {}
}));
