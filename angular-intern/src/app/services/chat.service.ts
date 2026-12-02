import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/data.model';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5188/api/chat';

  sendMessage(message: string): Observable<ApiResponse<{ reply: string }>> {
    return this.http.post<ApiResponse<{ reply: string }>>(this.apiUrl, { message });
  }
}
