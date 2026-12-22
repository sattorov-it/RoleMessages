import { useState } from "react";
import { request } from "../api";
import { ROLE_NAMES } from "../utils";

export default function Settings({ me, profile, onProfile, onLogout }) {
  const [firstName, setFirstName] = useState(profile?.firstName || "");
  const [lastName, setLastName] = useState(profile?.lastName || "");
  const [profileInfo, setProfileInfo] = useState("");
  const [current, setCurrent] = useState("");
  const [next, setNext] = useState("");
  const [passInfo, setPassInfo] = useState("");

  async function saveProfile(e) {
    e.preventDefault();
    const res = await request("PUT", "/users/profile", { firstName, lastName });
    if (res.ok) onProfile(res.data);
    setProfileInfo(res.ok ? "Профиль сохранён" : [res.message, ...res.errors].join(". "));
  }

  async function changePassword(e) {
    e.preventDefault();
    const res = await request("POST", "/auth/change-password", { currentPassword: current, newPassword: next });
    if (!res.ok) return setPassInfo([res.message, ...res.errors].join(". "));

    // после смены пароля старый токен недействителен
    alert("Пароль изменён. Войдите заново.");
    onLogout();
  }

  return (
    <section className="panel page narrow">
      <h1>Настройки</h1>
      <p className="muted">
        Телефон: {profile?.phone} · Роль: {ROLE_NAMES[me.role]}
      </p>

      <form onSubmit={saveProfile}>
        <h3>Профиль</h3>
        <input className="input" placeholder="Имя" required maxLength={50} value={firstName} onChange={(e) => setFirstName(e.target.value)} />
        <input className="input" placeholder="Фамилия" required maxLength={50} value={lastName} onChange={(e) => setLastName(e.target.value)} />
        <button className="btn">Сохранить</button>
        {profileInfo && <div className="hint">{profileInfo}</div>}
      </form>

      <form onSubmit={changePassword}>
        <h3>Смена пароля</h3>
        <input className="input" type="password" placeholder="Текущий пароль" required value={current} onChange={(e) => setCurrent(e.target.value)} />
        <input className="input" type="password" placeholder="Новый пароль" required value={next} onChange={(e) => setNext(e.target.value)} />
        <button className="btn">Сменить пароль</button>
        {passInfo && <div className="error">{passInfo}</div>}
      </form>
    </section>
  );
}
