import { Injectable, NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from './auth.service';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';

export interface ChatUser {
  employeeId: number;
  fullName: string;
  email: string;
  departmentName: string;
  unreadCount?: number;
}

export interface ChatMessage {
  id?: number;
  senderId: number;
  receiverId: number;
  content: string;
  sentAt: Date;
  isRead?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class InternalChatService {
  private baseUrl = 'http://localhost:5188';
  private apiUrl = this.baseUrl + '/api/internal-chat';
  private hubConnection: signalR.HubConnection | undefined;

  private messageSubject = new BehaviorSubject<ChatMessage | null>(null);
  public messageReceived$ = this.messageSubject.asObservable();

  private totalUnreadSubject = new BehaviorSubject<number>(0);
  public totalUnread$ = this.totalUnreadSubject.asObservable();

  constructor(private http: HttpClient, private authService: AuthService, private zone: NgZone) {
    this.startConnection();
  }

  private startConnection() {
    const token = this.authService.getToken();
    if (!token) return;

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.baseUrl + '/hubs/chat', {
        accessTokenFactory: () => this.authService.getToken() || ''
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.start()
      .then(() => console.log('SignalR connected'))
      .catch(err => console.error('Error while starting connection: ' + err));

    this.hubConnection.on('ReceiveMessage', (message: ChatMessage) => {
      this.zone.run(() => {
        this.messageSubject.next(message);
      });
    });
  }

  public setTotalUnread(count: number): void {
    this.totalUnreadSubject.next(count);
  }

  public updateTotalUnread(delta: number): void {
    const current = this.totalUnreadSubject.value;
    this.totalUnreadSubject.next(Math.max(0, current + delta));
  }

  public getUsers(): Observable<any> {
    return this.http.get(`${this.apiUrl}/users`).pipe(
      tap((res: any) => {
        if (res.success && res.data) {
          const total = res.data.reduce((sum: number, user: ChatUser) => sum + (user.unreadCount || 0), 0);
          this.setTotalUnread(total);
        }
      })
    );
  }

  public getHistory(otherUserId: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/history/${otherUserId}`);
  }

  public markAsRead(senderId: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/read/${senderId}`, {});
  }

  public async sendMessage(receiverId: number, content: string): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      await this.hubConnection.invoke('SendMessage', receiverId, content);
    } else {
      console.error('SignalR not connected');
      throw new Error('SignalR not connected');
    }
  }
}
