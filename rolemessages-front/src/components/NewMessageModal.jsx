import { useState } from "react";
import { request, upload } from "../api";
import { fullName, ROLE_NAMES } from "../utils";
import Icon from "./Icon.jsx";
import Avatar from "./Avatar.jsx";

const TYPES = [
  ["Private", "Личное", "конкретным", "lock"],
  ["Group", "Групповое", "нескольким", "users"],
  ["Announcement", "Объявление", "для всех", "megaphone"],
];

export default function NewMessageModal({ me, users, initial, onClose, onSent }) {
  const [type, setType] = useState("Private");
  const [picked, setPicked] = useState([]);
  const [search, setSearch] = useState("");
  const [subject, setSubject] = useState("");
  const [content, setContent] = useState(initial?.content || "");
  const [files, setFiles] = useState([]);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  // себя в список получателей не показываем
  const list = users.filter(
    (u) => u.id !== me.userId && fullName(u).toLowerCase().includes(search.toLowerCase())
  );

  function toggle(id) {
    setPicked(picked.includes(id) ? picked.filter((x) => x !== id) : [...picked, id]);
  }

  async function send() {
    if (type !== "Announcement") {
      const need = type === "Group" ? 2 : 1;
      if (picked.length < need) return setError("Выберите получателей: минимум " + need);
    }
    if (!subject.trim()) return setError("Введите тему");
    if (!content.trim()) return setError("Введите текст сообщения");

    setBusy(true);
    setError("");
    const res = await request("POST", "/messages", {
      subject,
      content,
      messageType: type,
      recipientIds: type === "Announcement" ? [] : picked,
    });

    if (!res.ok) {
      setBusy(false);
      return setError([res.message, ...res.errors].join(". "));
    }

    // файлы загружаем уже к созданному сообщению
    const failed = [];
    for (const file of files) {
      const up = await upload(file, res.data.id, null);
      if (!up.ok) failed.push(file.name + " (" + up.message + ")");
    }

    setBusy(false);
    onSent(failed.length ? "Сообщение отправлено, но файлы не загружены: " + failed.join(", ") : "Сообщение отправлено");
  }

  return (
    <div className="overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-head">
          <h2>
            <Icon name="send" size={22} /> Новое сообщение
          </h2>
          <button className="icon-btn" onClick={onClose}>
            <Icon name="x" />
          </button>
        </div>

        <div className="label">Тип сообщения</div>
        <div className="type-row">
          {TYPES.map(([value, title, hint, icon]) => (
            <button
              key={value}
              className={"type-btn type-" + value + (type === value ? " active" : "")}
              onClick={() => setType(value)}
            >
              <Icon name={icon} size={16} />
              <span>
                {title}
                <small>({hint})</small>
              </span>
            </button>
          ))}
        </div>

        {type !== "Announcement" && (
          <>
            <div className="label">Получатели *</div>
            <input
              className="input"
              placeholder="Поиск пользователей..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            <div className="picker">
              {list.map((u) => (
                <div
                  key={u.id}
                  className={"pick" + (picked.includes(u.id) ? " on" : "")}
                  onClick={() => toggle(u.id)}
                >
                  <Avatar name={fullName(u)} size={30} />
                  <span>
                    {fullName(u)}
                    <small>{ROLE_NAMES[u.role]}</small>
                  </span>
                  <i className="check">{picked.includes(u.id) && <Icon name="check" size={12} />}</i>
                </div>
              ))}
              <div className="pick" onClick={() => setPicked(list.map((u) => u.id))}>
                <Icon name="users" />
                <span>Выбрать всех</span>
              </div>
            </div>
          </>
        )}

        <div className="label">Тема *</div>
        <input className="input" maxLength={200} value={subject} onChange={(e) => setSubject(e.target.value)} />

        <div className="label">Сообщение *</div>
        <textarea
          className="input"
          rows={4}
          maxLength={5000}
          value={content}
          onChange={(e) => setContent(e.target.value)}
        />
        <div className="counter">{content.length}/5000</div>

        <label className="attach">
          <Icon name="clip" size={16} /> Прикрепить файлы (jpg, png, pdf, txt, docx, xlsx до 10 МБ)
          <input type="file" multiple hidden onChange={(e) => setFiles([...e.target.files])} />
        </label>
        {files.length > 0 && <div className="files">{files.map((f) => f.name).join(", ")}</div>}

        {error && <div className="error">{error}</div>}

        <div className="modal-foot">
          <button className="btn ghost" onClick={onClose}>
            Отмена
          </button>
          <button className="btn" disabled={busy} onClick={send}>
            <Icon name="send" size={16} /> {busy ? "Отправка..." : "Отправить"}
          </button>
        </div>
      </div>
    </div>
  );
}
