import { Component, ElementRef, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../../services/chat.service';

interface ChatMessage {
  id: number;
  text: string;
  isUser: boolean;
  time: Date;
  suggestions?: string[];
}

@Component({
  selector: 'app-chatbot',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="chatbot-container">
      <!-- Chat FAB -->
      <button class="chat-fab" (click)="toggleChat()" [class.hidden]="isOpen()">
        <span class="material-icons-round">smart_toy</span>
      </button>

      <!-- Chat Window -->
      <div class="chat-window" [class.open]="isOpen()">
        <div class="chat-header">
          <div class="header-info">
            <span class="material-icons-round ai-icon">smart_toy</span>
            <div>
              <h3>AI Trợ lý Nhân sự</h3>
              <small>Trực tuyến</small>
            </div>
          </div>
          <button class="close-btn" (click)="toggleChat()">
            <span class="material-icons-round">close</span>
          </button>
        </div>

        <div class="chat-messages" #scrollFrame>
          @for (msg of messages(); track msg.id) {
            <div class="message-wrapper" [class.user]="msg.isUser">
              @if (!msg.isUser) {
                <div class="msg-avatar">
                  <span class="material-icons-round">smart_toy</span>
                </div>
              }
              <div class="message">
                <div class="text" [innerHTML]="formatMessage(msg.text)"></div>
                <div class="time">{{ msg.time | date:'HH:mm' }}</div>
              </div>
            </div>
            
            @if (msg.suggestions && msg.suggestions.length > 0) {
              <div class="suggestions-container">
                @for (sug of msg.suggestions; track $index) {
                  <button class="suggestion-pill" (click)="useSuggestion(sug)">
                    {{ sug }}
                  </button>
                }
              </div>
            }
          }
          @if (isLoading()) {
            <div class="message-wrapper ai typing">
              <div class="msg-avatar">
                <span class="material-icons-round">smart_toy</span>
              </div>
              <div class="message">
                <div class="typing-indicator">
                  <span></span><span></span><span></span>
                </div>
              </div>
            </div>
          }
        </div>

        <div class="chat-input">
          <input 
            type="text" 
            [(ngModel)]="currentInput" 
            (keyup.enter)="sendMessage()" 
            placeholder="Hỏi AI về nội quy..." 
            [disabled]="isLoading()"
          />
          <button class="send-btn" (click)="sendMessage()" [disabled]="!currentInput.trim() || isLoading()">
            <span class="material-icons-round">send</span>
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .chatbot-container {
      position: fixed;
      bottom: 24px;
      right: 24px;
      z-index: 1000;
      font-family: 'Inter', sans-serif;
    }
    .chat-fab {
      width: 60px;
      height: 60px;
      border-radius: 50%;
      background: linear-gradient(135deg, var(--primary), var(--primary-light));
      color: white;
      border: none;
      box-shadow: 0 4px 15px rgba(var(--primary-rgb), 0.4);
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
    }
    .chat-fab:hover {
      transform: scale(1.05) translateY(-2px);
      box-shadow: 0 6px 20px rgba(var(--primary-rgb), 0.5);
    }
    .chat-fab .material-icons-round {
      font-size: 32px;
    }
    .chat-fab.hidden {
      transform: scale(0);
      opacity: 0;
      pointer-events: none;
    }
    
    .chat-window {
      position: absolute;
      bottom: 0;
      right: 0;
      width: 360px;
      height: 520px;
      background: white;
      border-radius: 20px;
      box-shadow: 0 10px 40px rgba(0,0,0,0.15);
      display: flex;
      flex-direction: column;
      overflow: hidden;
      transform: scale(0.8) translateY(20px);
      transform-origin: bottom right;
      opacity: 0;
      pointer-events: none;
      transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
    }
    .chat-window.open {
      transform: scale(1) translateY(0);
      opacity: 1;
      pointer-events: auto;
    }
    
    .chat-header {
      background: linear-gradient(135deg, var(--primary), var(--primary-light));
      color: white;
      padding: 16px 20px;
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .header-info {
      display: flex;
      align-items: center;
      gap: 12px;
    }
    .ai-icon {
      font-size: 36px;
      background: rgba(255,255,255,0.2);
      padding: 6px;
      border-radius: 50%;
    }
    .chat-header h3 { margin: 0; font-size: 1rem; font-weight: 600; }
    .chat-header small { color: rgba(255,255,255,0.8); font-size: 0.8rem; }
    .close-btn {
      background: transparent;
      border: none;
      color: white;
      cursor: pointer;
      opacity: 0.8;
      transition: opacity 0.2s;
    }
    .close-btn:hover { opacity: 1; }
    
    .chat-messages {
      flex: 1;
      padding: 20px;
      overflow-y: auto;
      background: #f8f9fa;
      display: flex;
      flex-direction: column;
      gap: 16px;
    }
    .message-wrapper {
      display: flex;
      gap: 10px;
      max-width: 85%;
    }
    .message-wrapper.user {
      align-self: flex-end;
      flex-direction: row-reverse;
    }
    .msg-avatar {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      background: var(--primary);
      color: white;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }
    .msg-avatar .material-icons-round { font-size: 20px; }
    .message {
      background: white;
      padding: 12px 16px;
      border-radius: 0 16px 16px 16px;
      box-shadow: 0 2px 5px rgba(0,0,0,0.05);
      font-size: 0.9rem;
      line-height: 1.5;
      color: var(--text-primary);
    }
    .message-wrapper.user .message {
      background: var(--primary);
      color: white;
      border-radius: 16px 16px 0 16px;
    }
    .time {
      font-size: 0.7rem;
      color: var(--text-muted);
      margin-top: 6px;
      text-align: right;
    }
    .message-wrapper.user .time { color: rgba(255,255,255,0.7); }
    
    .chat-input {
      padding: 16px;
      background: white;
      border-top: 1px solid var(--border);
      display: flex;
      gap: 10px;
    }
    .chat-input input {
      flex: 1;
      border: 1px solid var(--border);
      border-radius: 20px;
      padding: 10px 16px;
      font-size: 0.9rem;
      outline: none;
      transition: border-color 0.2s;
    }
    .chat-input input:focus { border-color: var(--primary); }
    .send-btn {
      width: 40px;
      height: 40px;
      border-radius: 50%;
      background: var(--primary);
      color: white;
      border: none;
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: background 0.2s;
    }
    .send-btn:hover:not(:disabled) { background: var(--primary-hover); }
    .send-btn:disabled { background: var(--border); cursor: not-allowed; }
    
    .typing-indicator {
      display: flex;
      gap: 4px;
      padding: 8px 4px;
    }
    .typing-indicator span {
      width: 6px;
      height: 6px;
      background: var(--text-muted);
      border-radius: 50%;
      animation: bounce 1.4s infinite ease-in-out both;
    }
    .typing-indicator span:nth-child(1) { animation-delay: -0.32s; }
    .typing-indicator span:nth-child(2) { animation-delay: -0.16s; }
    @keyframes bounce {
      0%, 80%, 100% { transform: scale(0); }
      40% { transform: scale(1); }
    }
    
    .suggestions-container {
      display: flex;
      flex-wrap: wrap;
      gap: 8px;
      margin-top: -8px;
      margin-bottom: 8px;
      padding-left: 42px;
    }
    .suggestion-pill {
      background: rgba(var(--primary-rgb), 0.1);
      color: var(--primary);
      border: 1px solid rgba(var(--primary-rgb), 0.2);
      border-radius: 16px;
      padding: 6px 12px;
      font-size: 0.8rem;
      cursor: pointer;
      transition: all 0.2s;
      text-align: left;
    }
    .suggestion-pill:hover {
      background: var(--primary);
      color: white;
    }
  `]
})
export class ChatbotComponent {
  private chatService = inject(ChatService);
  
  @ViewChild('scrollFrame') private scrollFrame!: ElementRef;

  isOpen = signal(false);
  isLoading = signal(false);
  messages = signal<ChatMessage[]>([
    {
      id: 1,
      text: 'Xin chào! Tôi là Trợ lý AI của SimpleERP. Tôi có thể giúp gì cho bạn?',
      isUser: false,
      time: new Date(),
      suggestions: ['Quy định đi trễ là gì?', 'Làm sao để xin nghỉ phép?']
    }
  ]);
  
  currentInput = '';
  private nextId = 2;

  toggleChat() {
    this.isOpen.update(v => !v);
  }

  useSuggestion(text: string) {
    this.currentInput = text;
    this.sendMessage();
  }

  sendMessage() {
    if (!this.currentInput.trim() || this.isLoading()) return;
    
    const userMsg = this.currentInput.trim();
    this.currentInput = '';
    
    // Add user message
    this.messages.update(msgs => [...msgs, {
      id: this.nextId++,
      text: userMsg,
      isUser: true,
      time: new Date()
    }]);
    
    this.scrollToBottom();
    this.isLoading.set(true);

    this.chatService.sendMessage(userMsg).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          const rawText = res.data.reply || '';
          
          // Parse suggestions from raw text
          const lines = rawText.split('\n');
          const suggestions: string[] = [];
          const mainTextLines: string[] = [];
          
          lines.forEach(line => {
            const trimmed = line.trim();
            if (trimmed.startsWith('SUGGEST:')) {
              suggestions.push(trimmed.substring(8).trim());
            } else {
              mainTextLines.push(line);
            }
          });

          this.messages.update(msgs => [...msgs, {
            id: this.nextId++,
            text: mainTextLines.join('\n').trim(),
            isUser: false,
            time: new Date(),
            suggestions: suggestions
          }]);
        }
        this.isLoading.set(false);
        this.scrollToBottom();
      },
      error: () => {
        this.messages.update(msgs => [...msgs, {
          id: this.nextId++,
          text: 'Xin lỗi, tôi không thể kết nối tới máy chủ lúc này.',
          isUser: false,
          time: new Date()
        }]);
        this.isLoading.set(false);
        this.scrollToBottom();
      }
    });
  }

  private scrollToBottom() {
    setTimeout(() => {
      try {
        if (this.scrollFrame) {
          this.scrollFrame.nativeElement.scrollTop = this.scrollFrame.nativeElement.scrollHeight;
        }
      } catch (err) {}
    }, 100);
  }
  
  // Basic markdown formatting for AI responses
  formatMessage(text: string): string {
    if (!text) return '';
    let formatted = text
      .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
      .replace(/\*(.*?)\*/g, '<em>$1</em>')
      .replace(/\n/g, '<br>');
    return formatted;
  }
}
