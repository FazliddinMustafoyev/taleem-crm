import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupService } from '../../services/group.service';
import { CourseService } from '../../services/course.service';
import { TeacherService } from '../../services/teacher.service';
import { GroupDto, CreateGroupDto, UpdateGroupDto } from '../../models/group.model';
import { CourseDto } from '../../models/course.model';
import { TeacherDto } from '../../models/teacher.model';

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
    showForm = false;
    editingId: number | null = null;
    form: CreateGroupDto = { groupName: '', courseId: 0, teacherId: 0, startDate: '', endDate: '' };

    constructor(private groupService: GroupService, private courseService: CourseService, private teacherService: TeacherService) { }

    ngOnInit() { this.load(); }

    load() {
        this.groupService.getAll().subscribe(d => this.groups = d);
        this.courseService.getAll().subscribe(d => this.courses = d);
        this.teacherService.getAll().subscribe(d => this.teachers = d);
    }

    openCreate() { this.editingId = null; this.form = { groupName: '', courseId: 0, teacherId: 0, startDate: '', endDate: '' }; this.showForm = true; }

    openEdit(g: GroupDto) {
        this.editingId = g.id;
        this.form = { groupName: g.groupName, courseId: g.courseId, teacherId: g.teacherId, startDate: g.startDate?.split('T')[0], endDate: g.endDate?.split('T')[0] };
        this.showForm = true;
    }

    save() {
        if (this.editingId) {
            this.groupService.update(this.editingId, this.form as UpdateGroupDto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            this.groupService.create(this.form).subscribe(() => { this.showForm = false; this.load(); });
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
