import { useState, useEffect } from "react";
import { request } from "../api";
import { formatDate } from "../utils";
import Icon from "../components/Icon.jsx";

export default function Notifications({ refreshKey, go, onChanged }) {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");

  async function load() {
    const res = await request("GET", "/notifications?page=1&pageSize=100");
    if (!res.ok) return setError(res.message);
    setError("");
    setItems(res.data.items);
  }

  useEffect(() => {
    load();
  }, [refreshKey]);

  async function open(n) {
    if (!n.isRead) {
      await request("PUT", "/notifications/" + n.id + "/read");
      onChanged();
    }
    if (n.messageId) go("message", n.messageId);
    else load();
  }

  async function readAll() {
    await request("PUT", "/notifications/read-all");
    onChanged();
    load();
  }

  return (
    <section className="panel page">
      <div className="feed-head">
        <h1>Уведомления</h1>
        <button className="btn ghost" onClick={readAll}>
          <Icon name="check" size={16} /> Прочитать все
        </button>
      </div>

      {error && <div className="error">{error}</div>}
      {!error && items.length === 0 && <div className="empty">Уведомлений нет</div>}

      {items.map((n) => (
        <div className={"row clickable" + (n.isRead ? "" : " unread")} key={n.id} onClick={() => open(n)}>
          <Icon name="bell" />
          <div className="grow">
            <b>{n.title}</b>
            <div className="muted small">{n.content}</div>
          </div>
          <span className="muted small">{formatDate(n.createdAt)}</span>
          {!n.isRead && <span className="badge-dot" />}
        </div>
      ))}
    </section>
  );
}
