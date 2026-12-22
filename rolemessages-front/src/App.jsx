import { useState, useEffect, useRef } from "react";
import { getToken, getUser, logoutLocal, request } from "./api";
import { startRealtime, stopRealtime } from "./realtime";
import { ROLE_NAMES, fullName } from "./utils";
import Icon from "./components/Icon.jsx";
import Avatar from "./components/Avatar.jsx";
import NewMessageModal from "./components/NewMessageModal.jsx";
import Login from "./pages/Login.jsx";
import Feed from "./pages/Feed.jsx";
import MyMessages from "./pages/MyMessages.jsx";
import MessageView from "./pages/MessageView.jsx";
import Notifications from "./pages/Notifications.jsx";
import Users from "./pages/Users.jsx";
import AuditLog from "./pages/AuditLog.jsx";
import Settings from "./pages/Settings.jsx";

export default function App() {
  const [loggedIn, setLoggedIn] = useState(!!getToken());
  const [view, setView] = useState({ page: "feed", id: null, from: "feed" });
  const [users, setUsers] = useState([]);
  const [profile, setProfile] = useState(null);
  const [unread, setUnread] = useState(0);
  const [refreshKey, setRefreshKey] = useState(0);
  const [activity, setActivity] = useState([]);
  const [toast, setToast] = useState("");
  const [search, setSearch] = useState("");
  const [compose, setCompose] = useState(null);
  const [theme, setTheme] = useState(localStorage.getItem("theme") || "dark");
  const searchRef = useRef(null);

  const me = getUser();

  // тема: тёмная или светлая
  useEffect(() => {
    document.documentElement.setAttribute("data-theme", theme);
    localStorage.setItem("theme", theme);
  }, [theme]);

  // Ctrl + K: фокус в поиск
  useEffect(() => {
    function onKey(e) {
      if (e.ctrlKey && e.key.toLowerCase() === "k") {
        e.preventDefault();
        searchRef.current?.focus();
      }
    }
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, []);

  function showToast(text) {
    setToast(text);
    setTimeout(() => setToast(""), 4000);
  }

  function addActivity(text) {
    const time = new Date().toLocaleTimeString("ru-RU", { hour: "2-digit", minute: "2-digit" });
    setActivity((old) => [{ text, time }, ...old].slice(0, 6));
  }

  async function loadUnread() {
    const res = await request("GET", "/notifications?page=1&pageSize=100");
    if (res.ok) setUnread(res.data.items.filter((n) => !n.isRead).length);
  }

  async function loadUsers() {
    const res = await request("GET", "/users?page=1&pageSize=100");
    if (res.ok) setUsers(res.data.items);
  }

  // после входа: загружаем данные и подключаем SignalR
  useEffect(() => {
    if (!loggedIn) return;

    loadUsers();
    loadUnread();
    request("GET", "/users/" + me.userId).then((res) => res.ok && setProfile(res.data));

    startRealtime({
      onMessage: (m) => {
        setRefreshKey((k) => k + 1);
        addActivity("Новое сообщение от " + m.senderName);
        showToast("Новое сообщение от " + m.senderName + ": " + m.subject);
      },
      onNotification: () => loadUnread(),
      onRead: () => {
        setRefreshKey((k) => k + 1);
        addActivity("Ваше сообщение прочитано");
      },
    });

    return () => stopRealtime();
  }, [loggedIn]);

  function go(page, id = null) {
    setView({ page, id, from: view.page === "message" ? view.from : view.page });
    setSearch("");
  }

  function logout() {
    stopRealtime();
    logoutLocal();
    setLoggedIn(false);
    setView({ page: "feed", id: null, from: "feed" });
  }

  if (!loggedIn) return <Login onLogin={() => setLoggedIn(true)} />;

  const items = [
    ["feed", "Общий чат", "chat"],
    ["my", "Мои сообщения", "mail"],
    ["notifications", "Уведомления", "bell"],
    ["users", "Пользователи", "user"],
    ["settings", "Настройки", "settings"],
  ];
  if (me.role === "Admin") items.splice(4, 0, ["audit", "Журнал действий", "log"]);

  const name = fullName(profile);

  return (
    <div className="app">
      <aside className="sidebar">
        <div className="brand">
          <span className="logo">
            <Icon name="chat" size={20} />
          </span>
          <div>
            RoleMessages
            <small>Корпоративный чат</small>
          </div>
        </div>

        <nav>
          {items.map(([page, title, icon]) => (
            <button key={page} className={"nav-btn" + (view.page === page ? " active" : "")} onClick={() => go(page)}>
              <Icon name={icon} />
              {title}
              {page === "notifications" && unread > 0 && <span className="badge">{unread > 99 ? "99+" : unread}</span>}
            </button>
          ))}
          <button className="nav-btn" onClick={logout}>
            <Icon name="logout" />
            Выход
          </button>
        </nav>

        <div className="me">
          <Avatar name={name} size={38} />
          <div>
            <b>{name || "..."}</b>
            <span className={"pill role-" + me.role}>{ROLE_NAMES[me.role]}</span>
          </div>
        </div>
      </aside>

      <div className="main">
        <header className="topbar">
          <div className="search">
            <Icon name="search" />
            <input ref={searchRef} placeholder="Поиск по сообщениям... (Ctrl + K)" value={search} onChange={(e) => setSearch(e.target.value)} />
          </div>
          <button className="icon-btn bell" onClick={() => go("notifications")}>
            <Icon name="bell" size={22} />
            {unread > 0 && <span className="badge small-badge">{unread > 99 ? "99+" : unread}</span>}
          </button>
          <button className="icon-btn" title="Тема" onClick={() => setTheme(theme === "dark" ? "light" : "dark")}>
            <Icon name={theme === "dark" ? "sun" : "moon"} size={22} />
          </button>
          <Avatar name={name} size={38} />
        </header>

        <main className="content">
          {view.page === "feed" && (
            <Feed search={search} refreshKey={refreshKey} go={go} onCompose={(content) => setCompose({ content })} activity={activity} role={me.role} />
          )}
          {view.page === "my" && <MyMessages search={search} refreshKey={refreshKey} go={go} />}
          {view.page === "message" && (
            <MessageView
              key={view.id}
              id={view.id}
              me={me}
              users={users}
              back={view.from}
              go={go}
              refreshKey={refreshKey}
              onChanged={() => {
                loadUnread();
                setRefreshKey((k) => k + 1);
              }}
            />
          )}
          {view.page === "notifications" && <Notifications refreshKey={refreshKey} go={go} onChanged={loadUnread} />}
          {view.page === "users" && <Users search={search} me={me} refreshKey={refreshKey} />}
          {view.page === "audit" && me.role === "Admin" && <AuditLog users={users} search={search} />}
          {view.page === "settings" && <Settings me={me} profile={profile} onProfile={setProfile} onLogout={logout} />}
        </main>
      </div>

      {compose && (
        <NewMessageModal
          me={me}
          users={users}
          initial={compose}
          onClose={() => setCompose(null)}
          onSent={(text) => {
            setCompose(null);
            setRefreshKey((k) => k + 1);
            showToast(text);
          }}
        />
      )}

      {toast && <div className="toast">{toast}</div>}
    </div>
  );
}
