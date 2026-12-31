// Lista bossów z bossowie.js.
const lista = document.getElementById("lista-bossow"), jezyk = document.documentElement.lang;
lista.append(...BOSSOWIE.map(b => {
  const li = document.createElement("li"), tlo = document.createElement("span"), img = new Image(480, 300);
  img.loading = "lazy";
  img.alt = "";
  img.src = lista.dataset.img + b.portret;
  tlo.append(img);
  li.append(tlo, b[jezyk]);
  return li;
}));

// Zapamiętuje wybrany język, wspólny dla wszystkich stron modów, i zachowuje miejsce na stronie przy zmianie.
document.querySelectorAll("[data-jezyk]").forEach(a => a.addEventListener("click", () => {
  a.hash = location.hash;
  try { localStorage.setItem("jezyk", a.dataset.jezyk); } catch (e) {}
}));
