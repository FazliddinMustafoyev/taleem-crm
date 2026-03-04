import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherService } from '../../services/teacher.service';
import { CourseService } from '../../services/course.service';
import { AuthService } from '../../services/auth.service';
import { TeacherDto, CreateTeacherDto, UpdateTeacherDto, TeacherSalaryDto } from '../../models/teacher.model';
import { CourseDto } from '../../models/course.model';

@Component({
    selector: 'app-teachers',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './teachers.component.html',
    styleUrl: './teachers.component.scss'
})
export class TeachersComponent implements OnInit {
    teachers: TeacherDto[] = [];
    courses: CourseDto[] = [];
    searchTerm = '';
    showForm = false;
    editingId: number | null = null;

    isAdmin = false;

    // Salary calculation
    showSalaryModal = false;
    currentTeacher: TeacherDto | null = null;
    startDate: string = '';
    endDate: string = new Date().toISOString().split('T')[0];
    calculatedSalary: TeacherSalaryDto | null = null;

    form: any = { firstName: '', lastName: '', phoneNumber: '', email: '', password: '', courseId: 0, salaryPercentage: 50 };

    constructor(
        private teacherService: TeacherService,
        private courseService: CourseService,
        private authService: AuthService
    ) { }

    ngOnInit() {
        this.isAdmin = this.authService.getUserRole() === 'Admin';

        // Default start date: beginning of current month
        const now = new Date();
        this.startDate = new Date(now.getFullYear(), now.getMonth(), 1).toISOString().split('T')[0];

        this.load();
    }

    load() {
        this.teacherService.getAll().subscribe(d => this.teachers = d);
        this.courseService.getAll().subscribe(d => this.courses = d);
    }

    get filtered() {
        if (!this.searchTerm) return this.teachers;
        const s = this.searchTerm.toLowerCase();
        return this.teachers.filter(t => t.fullName.toLowerCase().includes(s) || t.email.toLowerCase().includes(s));
    }

    openCreate() {
        this.editingId = null;
        this.form = { firstName: '', lastName: '', phoneNumber: '', email: '', password: '', courseId: 0, salaryPercentage: 50 };
        this.showForm = true;
    }

    openEdit(t: TeacherDto) {
        this.editingId = t.id;
        const parts = t.fullName.split(' ');
        this.form = {
            firstName: parts[0],
            lastName: parts.slice(1).join(' '),
            phoneNumber: t.phoneNumber,
            email: t.email,
            courseId: t.courseId,
            salaryPercentage: t.salaryPercentage
        };
        this.showForm = true;
    }

    openSalary(t: TeacherDto) {
        this.currentTeacher = t;
        this.calculatedSalary = null;
        this.showSalaryModal = true;
    }

    calculateSalary() {
        if (this.currentTeacher) {
            this.teacherService.getSalary(this.currentTeacher.id, this.startDate, this.endDate).subscribe(res => {
                this.calculatedSalary = res;
            });
        }
    }

    save() {
        if (this.editingId) {
            const dto: UpdateTeacherDto = {
                firstName: this.form.firstName,
                lastName: this.form.lastName,
                phoneNumber: this.form.phoneNumber,
                email: this.form.email,
                courseId: this.form.courseId,
                salaryPercentage: this.form.salaryPercentage
            };
            this.teacherService.update(this.editingId, dto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            const dto: CreateTeacherDto = { ...this.form };
            this.teacherService.create(dto).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deleteTeacher(id: number) {
        if (confirm('Delete this teacher?')) {
            this.teacherService.delete(id).subscribe({
                next: () => this.load(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete teacher. They may be linked to other records.');
                }
            });
        }
    }
}
