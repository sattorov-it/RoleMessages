import { useState, useEffect } from "react";
import { request } from "../api";
import { TYPE_NAMES, formatDate } from "../utils";
import Icon from "../components/Icon.jsx";
import Avatar from "../components/Avatar.jsx";

const TABS = [
  ["inbox", "Входящие"],
  ["sent", "Отправленные"],
  ["my", "Все мои"],
];

export default function MyMessages({ search, refreshKey, go }) {
  const [tab, setTab] = useState("inbox");
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [size, setSize] = useState(20);
  const [error, setError] = useState("");

  useEffect(() => {
    request("GET", "/messages/" + tab + "?page=1&pageSize=" + size).then((res) => {
      if (!res.ok) return setError(res.message);
      setError("");
      setItems(res.data.items);
      setTotal(res.data.totalCount);
    });
  }, [tab, size, refreshKey]);

  const text = search.toLowerCase();
  const shown = items.filter((m) => (m.subject + " " + m.senderName).toLowerCase().includes(text));

  return (
    <section className="panel page">
      <h1>Мои сообщения</h1>
      <div className="tabs">
        {TABS.map(([value, title]) => (
          <button
            key={value}
            className={"tab" + (tab === value ? " active" : "")}
            onClick={() => {
              setTab(value);
              setSize(20);
            }}
          >
            {title}
          </button>
        ))}
      </div>

      {error && <div className="error">{error}</div>}
      {!error && shown.length === 0 && <div className="empty">Сообщений нет</div>}

      {shown.map((m) => (
        <div className={"row clickable" + (m.isRead ? "" : " unread")} key={m.id} onClick={() => go("message", m.id)}>
          <Avatar name={m.senderName} size={36} />
          <div className="grow">
            <b>{m.subject}</b>
            <div className="muted small">
              {m.senderName} · {TYPE_NAMES[m.messageType]}
            </div>
          </div>
          <span className="muted small">{formatDate(m.createdAt)}</span>
          {!m.isRead && <span className="badge-dot" />}
        </div>
      ))}

      {items.length < total && size < 100 && (
        <button className="btn ghost more" onClick={() => setSize(size + 20)}>
          <Icon name="plus" size={14} /> Показать ещё ({items.length} из {total})
        </button>
      )}
    </section>
  );
}
