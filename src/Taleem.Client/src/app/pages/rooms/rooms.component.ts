import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RoomService } from '../../services/room.service';
import { RoomDto, RoomGroupDto, CreateRoomDto } from '../../models/room.model';

@Component({
    selector: 'app-rooms',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './rooms.component.html',
    styleUrl: './rooms.component.scss'
})
export class RoomsComponent implements OnInit {
    rooms: RoomDto[] = [];
    showForm = false;
    editingId: number | null = null;
    selectedRoom: RoomDto | null = null;

    form: CreateRoomDto = {
        name: '',
        capacity: 0,
        description: ''
    };

    constructor(private roomService: RoomService) { }

    ngOnInit() { this.load(); }

    load() { this.roomService.getAll().subscribe(d => { this.rooms = d; this.refreshSelected(); }); }

    refreshSelected() {
        if (this.selectedRoom) {
            const found = this.rooms.find(r => r.id === this.selectedRoom!.id);
            this.selectedRoom = found ?? null;
        }
    }

    openCreate() {
        this.editingId = null;
        this.form = { name: '', capacity: 0, description: '' };
        this.showForm = true;
    }

    openEdit(r: RoomDto) {
        this.editingId = r.id;
        this.form = { name: r.name, capacity: r.capacity, description: r.description };
        this.showForm = true;
    }

    save() {
        if (this.editingId) {
            this.roomService.update(this.editingId, this.form).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            this.roomService.create(this.form).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deleteRoom(id: number) {
        if (confirm('Delete this room?')) {
            this.roomService.delete(id).subscribe({
                next: () => { if (this.selectedRoom?.id === id) this.selectedRoom = null; this.load(); },
                error: (err) => {
                    console.error(err);
                    alert('Could not delete room. It may be linked to other records.');
                }
            });
        }
    }

    selectRoom(r: RoomDto) {
        this.selectedRoom = this.selectedRoom?.id === r.id ? null : r;
    }

    formatTime(t?: string): string {
        if (!t) return '-';
        // TimeSpan comes as "HH:MM:SS"
        const parts = t.split(':');
        if (parts.length < 2) return t;
        const h = parseInt(parts[0]);
        const m = parts[1];
        const ampm = h >= 12 ? 'PM' : 'AM';
        const h12 = h % 12 || 12;
        return `${h12}:${m} ${ampm}`;
    }

    getOccupancyPercent(r: RoomDto): number {
        return r.capacity > 0 ? Math.min(100, Math.round((r.groups.length / r.capacity) * 100)) : 0;
    }

    getStatusClass(r: RoomDto): string {
        const groups = r.groups.length;
        if (groups === 0) return 'status-free';
        return 'status-occupied';
    }

    getDaysList(days?: string): string[] {
        if (!days) return [];
        return days.split(',').map(d => d.trim()).filter(d => d.length > 0);
    }
}
