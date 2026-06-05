import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GameSort, GameBrowserList, GameEntity } from '../models/GameEntity';

@Injectable({ providedIn: 'root' })
export class GameService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5087/Game';

  browse(filters: { search?: string; sortBy?: GameSort }): Observable<GameBrowserList> {
    let params = new HttpParams();

    if (filters.search?.trim()) {
      params = params.set('search', filters.search.trim());
    }

    if (filters.sortBy?.trim()) {
      params = params.set('sortBy', filters.sortBy.trim());
    }

    return this.http.get<GameBrowserList>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GameEntity> {
    return this.http.get<GameEntity>(`${this.baseUrl}/${id}`);
  }

  create(request: GameEntity): Observable<GameEntity> {
    return this.http.post<GameEntity>(this.baseUrl, request);
  }

  update(id: number, request: GameEntity): Observable<GameEntity> {
    return this.http.put<GameEntity>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${id}`);
  }
}
