"use strict";

const DEFAULT_API = "http://localhost:5291";
const LS = { api: "auth_api_base", user: "auth_user", roles: "auth_roles" };

const $ = (sel) => document.querySelector(sel);
const $$ = (sel) => document.querySelectorAll(sel);

/* ---------- tárolás ---------- */
function load(key, fallback) {
  try {
    const v = localStorage.getItem(key);
    return v ? JSON.parse(v) : fallback;
  } catch { return fallback; }
}
function save(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); } catch { /* nincs tár */ }
}

let currentUser = load(LS.user, null);
let roles = load(LS.roles, []);

/* ---------- API ---------- */
function apiBase() {
  return ($("#apiBase").value.trim() || DEFAULT_API).replace(/\/+$/, "");
}

async function api(path, body) {
  let res;
  try {
    const opts = body === undefined
      ? { method: "GET" }
      : {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(body),
        };
    res = await fetch(apiBase() + path, opts);
  } catch {
    throw new Error("Nem érhető el az API (" + apiBase() + "). Fut a szerver? Be van kapcsolva a CORS?");
  }
  let data = null;
  try { data = await res.json(); } catch { /* üres válasz */ }
  if (!res.ok) {
    throw new Error((data && data.message) || ("Hiba: " + res.status));
  }
  return data;
}

/* ---------- UI segédek ---------- */
let alertTimer;
function showAlert(message, type = "ok") {
  const el = $("#alert");
  el.textContent = message;
  el.className = "alert " + type;
  clearTimeout(alertTimer);
  alertTimer = setTimeout(() => el.classList.add("hidden"), 6000);
}

function showView(name) {
  if (name === "dashboard" && !currentUser) name = "login";
  $$(".view").forEach((v) => v.classList.add("hidden"));
  $("#view-" + name).classList.remove("hidden");
  if (name === "dashboard") renderDashboard();
}

function renderNav() {
  const logged = !!currentUser;
  $$(".nav-guest").forEach((b) => b.classList.toggle("hidden", logged));
  $$(".nav-auth").forEach((b) => b.classList.toggle("hidden", !logged));
}

function renderDashboard() {
  const p = $("#profile");
  p.textContent = "";
  const rows = [
    ["Név", currentUser.name],
    ["E-mail", currentUser.email],
    ["ID", currentUser.id],
  ];
  for (const [k, v] of rows) {
    const dt = document.createElement("dt");
    dt.textContent = k;
    const dd = document.createElement("dd");
    if (k === "ID") {
      const code = document.createElement("code");
      code.textContent = v ?? "";
      dd.appendChild(code);
      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "copy";
      btn.textContent = "Használd";
      btn.addEventListener("click", () => { $("#assignUserId").value = v; });
      dd.appendChild(btn);
    } else {
      dd.textContent = v ?? "";
    }
    p.append(dt, dd);
  }
  if (!$("#assignUserId").value && currentUser.id) $("#assignUserId").value = currentUser.id;
  renderRoles();
  loadRoles();
}

async function loadRoles() {
  try {
    const data = await api("/roles");
    roles = (data.result || []).map((r) => ({ id: r.id, name: r.name }));
    save(LS.roles, roles);
  } catch (err) {
    showAlert("A szerepkörök betöltése nem sikerült: " + err.message, "error");
  }
  renderRoles();
}

function renderRoles() {
  const keep = $("#roleSelect").value;
  const sel = $("#roleSelect");
  sel.textContent = "";
  const empty = document.createElement("option");
  empty.value = "";
  empty.textContent = roles.length ? "— válassz —" : "(nincs mentett szerepkör)";
  sel.appendChild(empty);
  for (const r of roles) {
    const o = document.createElement("option");
    o.value = r.id;
    o.textContent = r.name;
    sel.appendChild(o);
  }
  if (keep && roles.some((r) => r.id === keep)) sel.value = keep;
}

function setUser(user) {
  currentUser = user;
  save(LS.user, user);
  renderNav();
}

/* ---------- események ---------- */
document.addEventListener("click", (e) => {
  const t = e.target.closest("[data-view]");
  if (t) {
    e.preventDefault();
    showView(t.dataset.view);
  }
});

$("#logoutBtn").addEventListener("click", () => {
  setUser(null);
  showView("login");
  showAlert("Kiléptél.");
});

$("#apiBase").addEventListener("change", () => save(LS.api, $("#apiBase").value.trim()));

async function submitForm(form, handler) {
  const btn = form.querySelector("button[type=submit]");
  btn.disabled = true;
  try {
    await handler(Object.fromEntries(new FormData(form)));
  } catch (err) {
    showAlert(err.message, "error");
  } finally {
    btn.disabled = false;
  }
}

$("#loginForm").addEventListener("submit", (e) => {
  e.preventDefault();
  submitForm(e.target, async (d) => {
    const data = await api("/users/login", { email: d.email, password: d.password });
    setUser(data.result);
    e.target.reset();
    showView("dashboard");
    showAlert(data.message || "Sikeres bejelentkezés");
  });
});

$("#registerForm").addEventListener("submit", (e) => {
  e.preventDefault();
  submitForm(e.target, async (d) => {
    const data = await api("/users/newUser", { name: d.name, email: d.email, password: d.password });
    e.target.reset();
    showView("login");
    showAlert((data.message || "Sikeres regisztráció") + " – most már beléphetsz.");
  });
});

$("#roleForm").addEventListener("submit", (e) => {
  e.preventDefault();
  submitForm(e.target, async (d) => {
    const data = await api("/roles/newRole", { name: d.name });
    const role = data.result;
    await loadRoles();
    if (role && role.id) $("#roleSelect").value = role.id;
    e.target.reset();
    showAlert("Szerepkör létrehozva: " + (role ? role.name : ""));
  });
});

$("#assignForm").addEventListener("submit", (e) => {
  e.preventDefault();
  submitForm(e.target, async (d) => {
    const roleId = $("#roleSelect").value || d.roleId.trim();
    if (!roleId) throw new Error("Válassz szerepkört, vagy add meg az ID-ját.");
    const data = await api("/userrole/assignRole", { userId: d.userId.trim(), roleId });
    showAlert(data.message || "Szerepkör felvéve");
  });
});

/* ---------- indulás ---------- */
$("#apiBase").value = load(LS.api, DEFAULT_API) || DEFAULT_API;
renderNav();
showView(currentUser ? "dashboard" : "login");
