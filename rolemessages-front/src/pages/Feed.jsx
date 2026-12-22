import { useState, useEffect } from "react";
import { request } from "../api";
import { TYPE_NAMES, formatDate, isToday, accessText } from "../utils";
import Icon from "../components/Icon.jsx";
import Avatar from "../components/Avatar.jsx";

const TABS = [
  ["all", "Все"],
  ["Private", "Личные"],
  ["Group", "Групповые"],
  ["Announcement", "Объявления"],
];

const TYPE_ICONS = { Private: "lock", Group: "users", Announcement: "megaphone" };

export default function Feed({ search, refreshKey, go, onCompose, activity, role }) {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [size, setSize] = useState(20);
  const [tab, setTab] = useState("all");
  const [draft, setDraft] = useState("");
  const [error, setError] = useState("");
  const [stats, setStats] = useState(null);

  useEffect(() => {
    request("GET", "/messages/feed?page=1&pageSize=" + size).then((res) => {
      if (!res.ok) return setError(res.message);
      setError("");
      setItems(res.data.items);
      setTotal(res.data.totalCount);
    });
  }, [size, refreshKey]);

  // статистику системы видит только Admin
  useEffect(() => {
    if (role === "Admin") request("GET", "/admin/statistics").then((res) => res.ok && setStats(res.data));
  }, [role, refreshKey]);

  function count(type) {
    return type === "all" ? items.length : items.filter((m) => m.messageType === type).length;
  }

  const text = search.toLowerCase();
  const shown = items.filter((m) => {
    if (tab !== "all" && m.messageType !== tab) return false;
    if (!text) return true;
    return (m.title + " " + (m.content || "") + " " + (m.senderName || "")).toLowerCase().includes(text);
  });

  return (
    <div className="feed-layout">
      <section className="panel feed">
        <div className="feed-head">
          <div>
            <h1>Общий чат</h1>
            <p className="muted">Все сообщения в одном месте</p>
          </div>
          <button className="btn" onClick={() => onCompose("")}>
            <Icon name="send" size={16} /> Новое сообщение
          </button>
        </div>

        <div className="tabs">
          {TABS.map(([value, title]) => (
            <button key={value} className={"tab" + (tab === value ? " active" : "")} onClick={() => setTab(value)}>
              {title} <span className="count">{count(value)}</span>
            </button>
          ))}
        </div>

        {error && <div className="error">{error}</div>}
        {!error && shown.length === 0 && <div className="empty">Сообщений нет</div>}

        <div className="feed-list">
          {shown.map((m, i) =>
            m.isConfidential ? (
              <div className="feed-row" key={"c" + i}>
                <div className="avatar secret">
                  <Icon name="lock" size={18} />
                </div>
                <div className="bubble type-Confidential">
                  <b>Конфиденциальное сообщение</b>
                  <div className="access">
                    <Icon name="lock" size={13} /> Содержимое скрыто
                  </div>
                </div>
              </div>
            ) : (
              <div className="feed-row" key={m.id}>
                <Avatar name={m.senderName} />
                <div className="bubble-wrap">
                  <div className="who">
                    <b>{m.senderName}</b>
                    <span className="muted">{formatDate(m.createdAt)}</span>
                  </div>
                  <div className={"bubble clickable type-" + m.messageType} onClick={() => go("message", m.id)}>
                    <div className="bubble-title">
                      <Icon name={TYPE_ICONS[m.messageType]} size={15} /> {TYPE_NAMES[m.messageType]}
                    </div>
                    <b>{m.title}</b>
                    <div className="bubble-text">{m.content}</div>
                    <div className="access">
                      <Icon name="eye" size={13} /> Доступно: {accessText(m.messageType)}
                    </div>
                  </div>
                </div>
              </div>
            )
          )}
        </div>

        {items.length < total && (
          <button className="btn ghost more" onClick={() => setSize(Math.min(size + 20, 100))} disabled={size >= 100}>
            Показать ещё ({items.length} из {total})
          </button>
        )}

        <form
          className="quick"
          onSubmit={(e) => {
            e.preventDefault();
            onCompose(draft);
            setDraft("");
          }}
        >
          <input className="input" placeholder="Написать сообщение..." value={draft} onChange={(e) => setDraft(e.target.value)} />
          <button className="btn round">
            <Icon name="send" size={18} />
          </button>
        </form>
      </section>

      <aside className="side">
        <div className="panel">
          <h3>Последние действия</h3>
          {activity.length === 0 && <p className="muted small">Пока тихо. Новые события появятся здесь сразу.</p>}
          {activity.map((a, i) => (
            <div className="activity" key={i}>
              <span className="dot" />
              <div>
                {a.text}
                <div className="muted small">{a.time}</div>
              </div>
            </div>
          ))}
        </div>

        <div className="panel">
          <h3>Статистика</h3>
          <div className="stats">
            <div>
              <span className="muted small">В ленте</span>
              <b>{total}</b>
            </div>
            <div>
              <span className="muted small">Сегодня</span>
              <b>{items.filter((m) => m.createdAt && isToday(m.createdAt)).length}</b>
            </div>
            {stats && (
              <>
                <div>
                  <span className="muted small">Пользователей</span>
                  <b>{stats.usersCount}</b>
                </div>
                <div>
                  <span className="muted small">Ответов</span>
                  <b>{stats.repliesCount}</b>
                </div>
              </>
            )}
          </div>
        </div>
      </aside>
    </div>
  );
}
