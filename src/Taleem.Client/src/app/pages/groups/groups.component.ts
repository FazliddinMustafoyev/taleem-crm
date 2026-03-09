import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupService } from '../../services/group.service';
import { CourseService } from '../../services/course.service';
import { TeacherService } from '../../services/teacher.service';
import { RoomService } from '../../services/room.service';
import { GroupDto, CreateGroupDto, UpdateGroupDto } from '../../models/group.model';
import { CourseDto } from '../../models/course.model';
import { TeacherDto } from '../../models/teacher.model';
import { RoomDto } from '../../models/room.model';

@Component({
    selector: 'app-groups',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './groups.component.html',
    styleUrl: './groups.component.scss'
})
export class GroupsComponent implements OnInit {
    groups: GroupDto[] = [];
    courses: CourseDto[] = [];
    teachers: TeacherDto[] = [];
    rooms: RoomDto[] = [];
    showForm = false;
    editingId: number | null = null;
    form: CreateGroupDto = { groupName: '', courseId: 0, teacherId: 0, startDate: '', endDate: '', roomId: undefined, startTime: undefined, endTime: undefined, daysOfWeek: undefined };

    constructor(
        private groupService: GroupService,
        private courseService: CourseService,
        private teacherService: TeacherService,
        private roomService: RoomService) { }

    ngOnInit() { this.load(); }

    load() {
        this.groupService.getAll().subscribe(d => this.groups = d);
        this.courseService.getAll().subscribe(d => this.courses = d);
        this.teacherService.getAll().subscribe(d => this.teachers = d);
        this.roomService.getAll().subscribe(d => this.rooms = d);
    }

    openCreate() {
        this.editingId = null;
        this.form = { groupName: '', courseId: 0, teacherId: 0, startDate: '', endDate: '', roomId: undefined, startTime: undefined, endTime: undefined, daysOfWeek: undefined };
        this.showForm = true;
    }

    openEdit(g: GroupDto) {
        this.editingId = g.id;
        this.form = {
            groupName: g.groupName,
            courseId: g.courseId,
            teacherId: g.teacherId,
            startDate: g.startDate?.split('T')[0],
            endDate: g.endDate?.split('T')[0],
            roomId: g.roomId,
            startTime: g.startTime,
            endTime: g.endTime,
            daysOfWeek: g.daysOfWeek
        };
        this.showForm = true;
    }

    /** Normalize "HH:MM" → "HH:MM:SS" so ASP.NET Core TimeSpan binder accepts it */
    private normalizeTime(t?: string): string | undefined {
        if (!t) return undefined;
        return t.length === 5 ? t + ':00' : t;
    }

    save() {
        const payload = {
            ...this.form,
            startTime: this.normalizeTime(this.form.startTime),
            endTime: this.normalizeTime(this.form.endTime)
        };

        if (this.editingId) {
            this.groupService.update(this.editingId, payload as UpdateGroupDto).subscribe({
                next: () => { this.showForm = false; this.load(); },
                error: (err) => { console.error(err); alert('Failed to update group.'); }
            });
        } else {
            this.groupService.create(payload).subscribe({
                next: () => { this.showForm = false; this.load(); },
                error: (err) => { console.error(err); alert('Failed to create group.'); }
            });
        }
    }

    deleteGroup(id: number) {
        if (confirm('Delete this group?')) {
            this.groupService.delete(id).subscribe({
                next: () => this.load(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete group. It may be linked to other records.');
                }
            });
        }
    }
}
