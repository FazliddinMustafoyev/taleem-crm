import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AttendanceService } from '../../services/attendance.service';
import { GroupService } from '../../services/group.service';
import { StudentService } from '../../services/student.service';
import { AttendanceDto, CreateAttendanceDto, BulkAttendanceDto } from '../../models/attendance.model';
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
    selectedGroupId: number = 0;

    // For bulk marking
    bulkDate: string = new Date().toISOString().split('T')[0];
    studentAttendances: { studentId: number, studentName: string, isPresent: boolean, isLate: boolean }[] = [];

    showBulkForm = false;

    constructor(
        private attendanceService: AttendanceService,
        private groupService: GroupService,
        private studentService: StudentService
    ) { }

    ngOnInit() {
        this.loadInitialData();
    }

    loadInitialData() {
        this.groupService.getAll().subscribe(d => this.groups = d);
        this.loadAllAttendances();
    }

    loadAllAttendances() {
        this.attendanceService.getAll().subscribe(d => this.attendances = d);
    }

    filterByGroup() {
        if (this.selectedGroupId) {
            this.attendanceService.getByGroupId(this.selectedGroupId).subscribe(d => this.attendances = d);
        } else {
            this.loadAllAttendances();
        }
    }

    openBulkMarking() {
        if (!this.selectedGroupId) {
            alert('Please select a group first');
            return;
        }

        this.studentService.getAll().subscribe(allStudents => {
            const studentsInGroup = allStudents.filter(s => s.groupId === Number(this.selectedGroupId));
            this.studentAttendances = studentsInGroup.map(s => ({
                studentId: s.id,
                studentName: s.fullName,
                isPresent: true,
                isLate: false
            }));
            this.showBulkForm = true;
        });
    }

    saveBulk() {
        const dto: BulkAttendanceDto = {
            groupId: Number(this.selectedGroupId),
            lessonDate: this.bulkDate,
            students: this.studentAttendances.map(s => ({
                studentId: s.studentId,
                isPresent: s.isPresent,
                isLate: s.isLate
            }))
        };

        this.attendanceService.bulkCreate(dto).subscribe(() => {
            this.showBulkForm = false;
            this.filterByGroup();
        });
    }

    deleteAttendance(id: number) {
        if (confirm('Delete this record?')) {
            this.attendanceService.delete(id).subscribe({
                next: () => this.filterByGroup(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete attendance record.');
                }
            });
        }
    }
}
