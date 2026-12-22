import { useState, useEffect } from "react";
import { request, upload, download } from "../api";
import { TYPE_NAMES, formatDate, accessText, fullName } from "../utils";
import Icon from "../components/Icon.jsx";
import Avatar from "../components/Avatar.jsx";

export default function MessageView({ id, me, users, back, go, refreshKey, onChanged }) {
  const [message, setMessage] = useState(null);
  const [replies, setReplies] = useState([]);
  const [text, setText] = useState("");
  const [file, setFile] = useState(null);
  const [error, setError] = useState("");
  const [info, setInfo] = useState("");

  async function load() {
    const res = await request("GET", "/messages/" + id);
    if (!res.ok) return setError(res.status === 403 ? "У вас нет доступа к этому сообщению" : res.message);
    setMessage(res.data);

    const rep = await request("GET", "/messages/" + id + "/replies?page=1&pageSize=100");
    if (rep.ok) setReplies(rep.data.items);

    // открыли чужое сообщение: отмечаем прочитанным
    if (!res.data.isRead && res.data.senderId !== me.userId) {
      await request("PUT", "/messages/" + id + "/read");
      onChanged();
    }
  }

  useEffect(() => {
    load();
  }, [id, refreshKey]);

  async function sendReply(e) {
    e.preventDefault();
    if (!text.trim()) return;
    setInfo("");

    const res = await request("POST", "/messages/" + id + "/replies", { content: text });
    if (!res.ok) return setInfo([res.message, ...res.errors].join(". "));

    if (file) {
      const up = await upload(file, null, res.data.id);
      if (!up.ok) setInfo("Ответ отправлен, но файл не загружен: " + up.message);
    }
    setText("");
    setFile(null);
    load();
  }

  async function removeReply(replyId) {
    if (!confirm("Удалить ответ?")) return;
    const res = await request("DELETE", "/replies/" + replyId);
    if (res.ok) load();
    else setInfo(res.message);
  }

  async function removeMessage() {
    if (!confirm("Удалить сообщение?")) return;
    const res = await request("DELETE", "/messages/" + id);
    if (res.ok) {
      onChanged();
      go(back);
    } else setInfo(res.message);
  }

  function names(ids) {
    return ids.map((x) => fullName(users.find((u) => u.id === x)) || "Пользователь").join(", ");
  }

  async function removeFile(fileId) {
    if (!confirm("Удалить файл?")) return;
    const res = await request("DELETE", "/attachments/" + fileId);
    if (res.ok) load();
    else setInfo(res.message);
  }

  // canDelete: файл может удалить только автор сообщения или ответа
  function files(list, canDelete) {
    return (
      <div className="files">
        {list.map((a) => (
          <span className="file-wrap" key={a.id}>
            <button className="file" onClick={() => download(a.id, a.fileName)}>
              <Icon name="download" size={14} /> {a.fileName} ({Math.ceil(a.fileSize / 1024)} КБ)
            </button>
            {canDelete && (
              <button className="icon-btn" title="Удалить файл" onClick={() => removeFile(a.id)}>
                <Icon name="x" size={14} />
              </button>
            )}
          </span>
        ))}
      </div>
    );
  }

  return (
    <section className="panel page">
      <button className="btn ghost" onClick={() => go(back)}>
        <Icon name="back" size={16} /> Назад
      </button>

      {error && <div className="error">{error}</div>}

      {message && (
        <>
          <div className="msg-head">
            <Avatar name={message.senderName} size={48} />
            <div className="grow">
              <b>{message.senderName}</b>
              <div className="muted small">{formatDate(message.createdAt)}</div>
            </div>
            {message.senderId === me.userId && (
              <button className="btn danger" onClick={removeMessage}>
                <Icon name="trash" size={15} /> Удалить
              </button>
            )}
          </div>

          <div className={"bubble type-" + message.messageType}>
            <div className="bubble-title">{TYPE_NAMES[message.messageType]}</div>
            <h2>{message.subject}</h2>
            <p className="pre">{message.content}</p>
            {message.attachments.length > 0 && files(message.attachments, message.senderId === me.userId)}
            <div className="access">
              <Icon name="eye" size={13} /> Доступно: {accessText(message.messageType)}
            </div>
          </div>

          {message.recipientIds.length > 0 && (
            <p className="muted small">Получатели: {names(message.recipientIds)}</p>
          )}

          <h3>Ответы ({replies.length})</h3>
          {replies.map((r) => (
            <div className="reply" key={r.id}>
              <Avatar name={r.senderName} size={32} />
              <div className="grow">
                <b>{r.senderName}</b> <span className="muted small">{formatDate(r.createdAt)}</span>
                <p className="pre">{r.content}</p>
                {r.attachments.length > 0 && files(r.attachments, r.senderId === me.userId)}
              </div>
              {r.senderId === me.userId && (
                <button className="icon-btn" title="Удалить" onClick={() => removeReply(r.id)}>
                  <Icon name="trash" size={16} />
                </button>
              )}
            </div>
          ))}

          <form className="reply-form" onSubmit={sendReply}>
            <textarea className="input" rows={3} maxLength={5000} placeholder="Ваш ответ..." value={text} onChange={(e) => setText(e.target.value)} />
            <div className="reply-actions">
              <label className="attach">
                <Icon name="clip" size={16} /> {file ? file.name : "Прикрепить файл"}
                <input type="file" hidden onChange={(e) => setFile(e.target.files[0] || null)} />
              </label>
              <button className="btn">
                <Icon name="send" size={16} /> Ответить
              </button>
            </div>
            {info && <div className="error">{info}</div>}
          </form>
        </>
      )}
    </section>
  );
}
