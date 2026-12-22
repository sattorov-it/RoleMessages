import { useState, useEffect } from "react";
import { request } from "../api";
import { formatDate, fullName } from "../utils";

export default function AuditLog({ users, search }) {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [size, setSize] = useState(20);
  const [error, setError] = useState("");

  useEffect(() => {
    request("GET", "/admin/audit-logs?page=1&pageSize=" + size).then((res) => {
      if (!res.ok) return setError(res.message);
      setError("");
      setItems(res.data.items);
      setTotal(res.data.totalCount);
    });
  }, [size]);

  function userName(id) {
    return fullName(users.find((u) => u.id === id)) || id;
  }

  const text = search.toLowerCase();
  const shown = items.filter((a) => (a.action + " " + a.entityName + " " + a.details + " " + userName(a.userId)).toLowerCase().includes(text));

  return (
    <section className="panel page">
      <h1>Журнал действий</h1>
      {error && <div className="error">{error}</div>}

      <table className="table">
        <thead>
          <tr>
            <th>Дата</th>
            <th>Пользователь</th>
            <th>Действие</th>
            <th>Объект</th>
            <th>Детали</th>
          </tr>
        </thead>
        <tbody>
          {shown.map((a) => (
            <tr key={a.id}>
              <td>{formatDate(a.createdAt)}</td>
              <td>{userName(a.userId)}</td>
              <td>{a.action}</td>
              <td>{a.entityName}</td>
              <td>{a.details}</td>
            </tr>
          ))}
        </tbody>
      </table>

      {items.length < total && size < 100 && (
        <button className="btn ghost more" onClick={() => setSize(size + 20)}>
          Показать ещё ({items.length} из {total})
        </button>
      )}
    </section>
  );
}
