import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { RoomDto, CreateRoomDto, UpdateRoomDto } from '../models/room.model';

@Injectable({ providedIn: 'root' })
export class RoomService {
    private url = `${environment.apiUrl}/Rooms`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<RoomDto[]> {
        return this.http.get<RoomDto[]>(this.url);
    }

    getById(id: number): Observable<RoomDto> {
        return this.http.get<RoomDto>(`${this.url}/${id}`);
    }

    create(dto: CreateRoomDto): Observable<RoomDto> {
        return this.http.post<RoomDto>(this.url, dto);
    }

    update(id: number, dto: UpdateRoomDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
