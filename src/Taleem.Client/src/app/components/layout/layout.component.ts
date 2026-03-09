import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-layout',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './layout.component.html',
    styleUrl: './layout.component.scss'
})
export class LayoutComponent {
    sidebarCollapsed = false;

    navItems = [
        { path: '/dashboard', icon: '📊', label: 'Dashboard' },
        { path: '/students', icon: '👨‍🎓', label: 'Students' },
        { path: '/teachers', icon: '👨‍🏫', label: 'Teachers' },
        { path: '/courses', icon: '📚', label: 'Courses' },
        { path: '/groups', icon: '👥', label: 'Groups' },
        { path: '/attendance', icon: '✅', label: 'Attendance' },
        { path: '/payments', icon: '💰', label: 'Payments' },
        { path: '/finance', icon: '💸', label: 'Finance' },
        { path: '/rooms', icon: '🏫', label: 'Rooms' },
    ];

    constructor(public authService: AuthService) { }

    toggleSidebar() {
        this.sidebarCollapsed = !this.sidebarCollapsed;
    }

    logout() {
        this.authService.logout();
        window.location.href = '/login';
    }
}
