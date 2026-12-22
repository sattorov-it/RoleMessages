import { useState, useEffect } from "react";
import { request } from "../api";
import { ROLE_NAMES, fullName } from "../utils";
import Avatar from "../components/Avatar.jsx";

export default function Users({ search, me, refreshKey }) {
  const isAdmin = me.role === "Admin";
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");

  // Admin видит и заблокированных, остальные только активных
  async function load() {
    const res = await request("GET", (isAdmin ? "/admin/users" : "/users") + "?page=1&pageSize=100");
    if (!res.ok) return setError(res.message);
    setError("");
    setItems(res.data.items);
  }

  useEffect(() => {
    load();
  }, [refreshKey]);

  async function changeRole(id, role) {
    const res = await request("PUT", "/admin/users/" + id + "/role", { role });
    if (!res.ok) setError(res.message);
    load();
  }

  async function toggleBlock(user) {
    const res = await request("PUT", "/admin/users/" + user.id + (user.isBlocked ? "/unblock" : "/block"));
    if (!res.ok) setError(res.message);
    load();
  }

  const text = search.toLowerCase();
  const shown = items.filter((u) => (fullName(u) + " " + u.phone).toLowerCase().includes(text));

  return (
    <section className="panel page">
      <h1>Пользователи</h1>
      <p className="muted">{isAdmin ? "Управление сотрудниками компании" : "Сотрудники компании"}</p>
      {error && <div className="error">{error}</div>}

      <table className="table">
        <thead>
          <tr>
            <th>ФИО</th>
            <th>Телефон</th>
            <th>Роль</th>
            <th>Статус</th>
            {isAdmin && <th>Действия</th>}
          </tr>
        </thead>
        <tbody>
          {shown.map((u) => (
            <tr key={u.id}>
              <td>
                <div className="cell">
                  <Avatar name={fullName(u)} size={32} /> {fullName(u)}
                </div>
              </td>
              <td>{u.phone}</td>
              <td>
                {isAdmin && u.id !== me.userId ? (
                  <select className="input small-select" value={u.role} onChange={(e) => changeRole(u.id, e.target.value)}>
                    {Object.entries(ROLE_NAMES).map(([value, title]) => (
                      <option key={value} value={value}>
                        {title}
                      </option>
                    ))}
                  </select>
                ) : (
                  <span className={"pill role-" + u.role}>{ROLE_NAMES[u.role]}</span>
                )}
              </td>
              <td>
                <span className={u.isBlocked ? "status off" : "status on"}>{u.isBlocked ? "Заблокирован" : "Активен"}</span>
              </td>
              {isAdmin && (
                <td>
                  {u.id !== me.userId && (
                    <button className="btn ghost" onClick={() => toggleBlock(u)}>
                      {u.isBlocked ? "Разблокировать" : "Заблокировать"}
                    </button>
                  )}
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
      {items.length >= 100 && <p className="muted small">Показаны первые 100 пользователей</p>}
    </section>
  );
}
