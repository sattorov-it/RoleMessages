import { useState } from "react";
import { request, setToken, saveUser } from "../api";
import Icon from "../components/Icon.jsx";

export default function Login({ onLogin }) {
  const [mode, setMode] = useState("login");
  const [form, setForm] = useState({ firstName: "", lastName: "", phone: "", email: "", password: "" });
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  function change(field, value) {
    setForm({ ...form, [field]: value });
  }

  async function submit(e) {
    e.preventDefault();
    setBusy(true);
    setError("");

    const body =
      mode === "login"
        ? { phone: form.phone, password: form.password }
        : { ...form, email: form.email || null };
    const res = await request("POST", mode === "login" ? "/auth/login" : "/auth/register", body);
    setBusy(false);

    if (!res.ok) return setError([res.message, ...res.errors.filter((x) => x !== res.message)].join(". "));

    setToken(res.data.token);
    saveUser(res.data);
    onLogin();
  }

  return (
    <div className="login-page">
      <form className="login-box" onSubmit={submit}>
        <div className="brand big">
          <span className="logo">
            <Icon name="chat" size={22} />
          </span>
          <div>
            RoleMessages
            <small>Корпоративный чат</small>
          </div>
        </div>

        <div className="tabs">
          <button type="button" className={"tab" + (mode === "login" ? " active" : "")} onClick={() => setMode("login")}>
            Вход
          </button>
          <button type="button" className={"tab" + (mode === "register" ? " active" : "")} onClick={() => setMode("register")}>
            Регистрация
          </button>
        </div>

        {mode === "register" && (
          <>
            <input className="input" placeholder="Имя" required maxLength={50} value={form.firstName} onChange={(e) => change("firstName", e.target.value)} />
            <input className="input" placeholder="Фамилия" required maxLength={50} value={form.lastName} onChange={(e) => change("lastName", e.target.value)} />
          </>
        )}
        <input className="input" placeholder="Номер телефона (992900000000)" required value={form.phone} onChange={(e) => change("phone", e.target.value)} />
        {mode === "register" && (
          <input className="input" type="email" placeholder="Email (необязательно)" value={form.email} onChange={(e) => change("email", e.target.value)} />
        )}
        <input className="input" type="password" placeholder="Пароль" required value={form.password} onChange={(e) => change("password", e.target.value)} />
        {mode === "register" && <div className="hint">Пароль: от 6 символов, заглавная и строчная буква, цифра и спецсимвол</div>}

        {error && <div className="error">{error}</div>}
        <button className="btn wide" disabled={busy}>
          {busy ? "Подождите..." : mode === "login" ? "Войти" : "Зарегистрироваться"}
        </button>
      </form>
    </div>
  );
}
