import * as signalR from '@microsoft/signalr';
import { API_URL } from '../api/client';

export function createHubConnection() {
  return new signalR.HubConnectionBuilder()
    .withUrl(`${API_URL}/hubs/maintenances`, {
      accessTokenFactory: () => localStorage.getItem('token') || '',
    })
    .withAutomaticReconnect()
    .build();
}