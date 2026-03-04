import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { News } from '../models/news.model';

@Injectable({
    providedIn: 'root'
})
export class NewsService {
    private apiUrl = `${environment.apiUrl}/News`;

    constructor(private http: HttpClient) { }

    getAll(onlyPublished: boolean = true): Observable<News[]> {
        return this.http.get<News[]>(`${this.apiUrl}?onlyPublished=${onlyPublished}`);
    }

    getById(id: number): Observable<News> {
        return this.http.get<News>(`${this.apiUrl}/${id}`);
    }

    create(news: News): Observable<News> {
        return this.http.post<News>(this.apiUrl, news);
    }

    update(id: number, news: News): Observable<News> {
        return this.http.put<News>(`${this.apiUrl}/${id}`, news);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }
}
