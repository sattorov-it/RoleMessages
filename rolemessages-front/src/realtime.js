import * as signalR from "@microsoft/signalr";
import { HUB_URL, getToken } from "./api";

let connection = null;

// События сервера: ReceiveMessage, ReceiveNotification, MessageRead
export function startRealtime(handlers) {
  connection = new signalR.HubConnectionBuilder()
    .withUrl(HUB_URL, { accessTokenFactory: () => getToken() })
    .withAutomaticReconnect()
    .build();

  connection.on("ReceiveMessage", handlers.onMessage);
  connection.on("ReceiveNotification", handlers.onNotification);
  connection.on("MessageRead", handlers.onRead);

  connection.start().catch(() => {
    // без SignalR всё работает, просто нет уведомлений в реальном времени
  });
}

export function stopRealtime() {
  if (connection) connection.stop();
  connection = null;
}
