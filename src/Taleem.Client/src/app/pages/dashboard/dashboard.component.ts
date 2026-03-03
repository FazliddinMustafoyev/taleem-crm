import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StudentService } from '../../services/student.service';
import { TeacherService } from '../../services/teacher.service';
import { CourseService } from '../../services/course.service';
import { GroupService } from '../../services/group.service';
import { PaymentService } from '../../services/payment.service';

@Component({
    selector: 'app-dashboard',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './dashboard.component.html',
    styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
    stats = {
        students: 0,
        teachers: 0,
        courses: 0,
        groups: 0,
        unpaidPayments: 0
    };
    loading = true;

    constructor(
        private studentService: StudentService,
        private teacherService: TeacherService,
        private courseService: CourseService,
        private groupService: GroupService,
        private paymentService: PaymentService
    ) { }

    ngOnInit() {
        this.loadStats();
    }

    loadStats() {
        this.studentService.getAll().subscribe(d => this.stats.students = d.length);
        this.teacherService.getAll().subscribe(d => this.stats.teachers = d.length);
        this.courseService.getAll().subscribe(d => this.stats.courses = d.length);
        this.groupService.getAll().subscribe(d => this.stats.groups = d.length);
        this.paymentService.getUnpaid().subscribe({
            next: d => { this.stats.unpaidPayments = d.length; this.loading = false; },
            error: () => this.loading = false
        });
    }
}
