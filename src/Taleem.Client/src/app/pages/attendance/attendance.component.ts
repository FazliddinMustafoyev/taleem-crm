import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AttendanceService } from '../../services/attendance.service';
import { GroupService } from '../../services/group.service';
import { StudentService } from '../../services/student.service';
import { AttendanceDto, CreateAttendanceDto } from '../../models/attendance.model';
import { GroupDto } from '../../models/group.model';
import { StudentDto } from '../../models/student.model';

@Component({
    selector: 'app-attendance',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './attendance.component.html',
    styleUrl: './attendance.component.scss'
})
export class AttendanceComponent implements OnInit {
    attendances: AttendanceDto[] = [];
    groups: GroupDto[] = [];
    students: StudentDto[] = [];
    selectedGroupId: number = 0;
    showForm = false;

    form: CreateAttendanceDto = { studentId: 0, groupId: 0, lessonDate: '', isPresent: true, isLate: false };

    constructor(
        private attendanceService: AttendanceService,
        private groupService: GroupService,
        private studentService: StudentService
    ) { }

    ngOnInit() {
        this.attendanceService.getAll().subscribe(d => this.attendances = d);
        this.groupService.getAll().subscribe(d => this.groups = d);
        this.studentService.getAll().subscribe(d => this.students = d);
    }

    filterByGroup() {
        if (this.selectedGroupId) {
            this.attendanceService.getByGroupId(this.selectedGroupId).subscribe(d => this.attendances = d);
        } else {
            this.attendanceService.getAll().subscribe(d => this.attendances = d);
        }
    }

    openCreate() {
        this.form = { studentId: 0, groupId: 0, lessonDate: new Date().toISOString().split('T')[0], isPresent: true, isLate: false };
        this.showForm = true;
    }

    save() {
        this.attendanceService.create(this.form).subscribe(() => { this.showForm = false; this.filterByGroup(); });
    }

    deleteAttendance(id: number) {
        if (confirm('Delete this record?')) this.attendanceService.delete(id).subscribe(() => this.filterByGroup());
    }
}
