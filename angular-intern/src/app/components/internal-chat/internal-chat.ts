import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InternalChatService, ChatUser, ChatMessage } from '../../services/internal-chat.service';
import { AuthService } from '../../services/auth.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-internal-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './internal-chat.html',
  styleUrls: ['./internal-chat.css']
})
export class InternalChatComponent implements OnInit, OnDestroy, AfterViewChecked {
  users: ChatUser[] = [];
  selectedUser: ChatUser | null = null;
  messages: ChatMessage[] = [];
  newMessage: string = '';
  currentUserId: number = 0;
  private messageSub: Subscription | undefined;
  
  @ViewChild('chatMessagesContainer') private chatMessagesContainer!: ElementRef;

  constructor(
    private chatService: InternalChatService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const user = this.authService.currentUser();
    if (user) {
      this.currentUserId = user.employeeId;
    }

    this.chatService.getUsers().subscribe(res => {
      if (res.success) {
        this.users = res.data.filter((u: ChatUser) => u.employeeId !== this.currentUserId);
      }
    });

    this.messageSub = this.chatService.messageReceived$.subscribe(msg => {
      if (msg) {
        if (
          this.selectedUser &&
          (
            (msg.senderId === this.selectedUser.employeeId && msg.receiverId === this.currentUserId) ||
            (msg.senderId === this.currentUserId && msg.receiverId === this.selectedUser.employeeId)
          )
        ) {
          this.messages.push(msg);
          
          if (msg.senderId === this.selectedUser.employeeId) {
            this.chatService.markAsRead(msg.senderId).subscribe();
          }
        } else if (msg.receiverId === this.currentUserId) {
          const sender = this.users.find(u => u.employeeId === msg.senderId);
          if (sender) {
            sender.unreadCount = (sender.unreadCount || 0) + 1;
            this.chatService.updateTotalUnread(1);
          }
        }
      }
    });
  }

  ngAfterViewChecked() {
    this.scrollToBottom();
  }

  ngOnDestroy(): void {
    if (this.messageSub) {
      this.messageSub.unsubscribe();
    }
  }

  selectUser(user: ChatUser): void {
    this.selectedUser = user;
    
    if (user.unreadCount && user.unreadCount > 0) {
      this.chatService.updateTotalUnread(-user.unreadCount);
      user.unreadCount = 0;
      this.chatService.markAsRead(user.employeeId).subscribe();
    }

    this.chatService.getHistory(user.employeeId).subscribe(res => {
      if (res.success) {
        this.messages = res.data;
      }
    });
  }

  async sendMessage(): Promise<void> {
    if (!this.newMessage.trim() || !this.selectedUser) return;
    try {
      await this.chatService.sendMessage(this.selectedUser.employeeId, this.newMessage);
      this.newMessage = '';
    } catch (error) {
      console.error('Error sending message', error);
    }
  }

  scrollToBottom(): void {
    try {
      this.chatMessagesContainer.nativeElement.scrollTop = this.chatMessagesContainer.nativeElement.scrollHeight;
    } catch (err) {}
  }
}
