import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { UserDto, CreateUserDto, LoginDto } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
    private url = `${environment.apiUrl}/Users`;
    private currentUserSubject = new BehaviorSubject<UserDto | null>(null);
    currentUser$ = this.currentUserSubject.asObservable();

    constructor(private http: HttpClient) {
        const stored = localStorage.getItem('taleem_user');
        if (stored) {
            this.currentUserSubject.next(JSON.parse(stored));
        }
    }

    get isLoggedIn(): boolean {
        return this.currentUserSubject.value !== null;
    }

    get currentUser(): UserDto | null {
        return this.currentUserSubject.value;
    }

    login(dto: LoginDto): Observable<UserDto> {
        return this.http.post<UserDto>(`${this.url}/login`, dto).pipe(
            tap(user => {
                localStorage.setItem('taleem_user', JSON.stringify(user));
                this.currentUserSubject.next(user);
            })
        );
    }

    getUserRole(): string | null {
        const role = this.currentUserSubject.value?.role;
        if (role === 1) return 'Admin';
        if (role === 2) return 'Manager';
        if (role === 3) return 'Accountant';
        return null;
    }

    logout(): void {
        localStorage.removeItem('taleem_user');
        this.currentUserSubject.next(null);
    }

    getAll(): Observable<UserDto[]> {
        return this.http.get<UserDto[]>(this.url);
    }

    create(dto: CreateUserDto): Observable<UserDto> {
        return this.http.post<UserDto>(this.url, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
