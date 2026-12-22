export const ROLE_NAMES = {
  Admin: "Администратор",
  Director: "Директор",
  Manager: "Менеджер",
  Employee: "Сотрудник",
};

export const TYPE_NAMES = {
  Private: "Личное сообщение",
  Group: "Групповое сообщение",
  Announcement: "Объявление для всех",
};

export function fullName(user) {
  return user ? user.firstName + " " + user.lastName : "";
}

// сервер отдаёт время в UTC
function toDate(iso) {
  const text = /Z|[+-]\d\d:\d\d$/.test(iso) ? iso : iso + "Z";
  return new Date(text);
}

export function formatDate(iso) {
  if (!iso) return "";
  const date = toDate(iso);
  const time = date.toLocaleTimeString("ru-RU", { hour: "2-digit", minute: "2-digit" });
  const today = new Date();
  const yesterday = new Date();
  yesterday.setDate(today.getDate() - 1);

  if (date.toDateString() === today.toDateString()) return "Сегодня, " + time;
  if (date.toDateString() === yesterday.toDateString()) return "Вчера, " + time;
  return date.toLocaleDateString("ru-RU") + " " + time;
}

export function isToday(iso) {
  return toDate(iso).toDateString() === new Date().toDateString();
}

// кто видит сообщение
export function accessText(type) {
  if (type === "Announcement") return "Всем сотрудникам";
  if (type === "Group") return "Участникам группы";
  return "Вам и отправителю";
}
