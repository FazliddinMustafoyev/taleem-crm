import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FinanceService } from '../../services/finance.service';
import { NewsService } from '../../services/news.service';
import { StudentService } from '../../services/student.service';
import { TeacherService } from '../../services/teacher.service';
import { GroupService } from '../../services/group.service';
import { PaymentService } from '../../services/payment.service';
import { DashboardStats } from '../../models/finance.model';
import { News } from '../../models/news.model';
import { forkJoin } from 'rxjs';

@Component({
    selector: 'app-dashboard',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './dashboard.component.html',
    styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
    financeStats?: DashboardStats;
    news: News[] = [];
    stats = {
        students: 0,
        teachers: 0,
        groups: 0,
        unpaidPayments: 0
    };
    loading = true;
    selectedMonth: number;
    selectedYear: number;
    months = [
        { id: 1, name: 'January' }, { id: 2, name: 'February' }, { id: 3, name: 'March' },
        { id: 4, name: 'April' }, { id: 5, name: 'May' }, { id: 6, name: 'June' },
        { id: 7, name: 'July' }, { id: 8, name: 'August' }, { id: 9, name: 'September' },
        { id: 10, name: 'October' }, { id: 11, name: 'November' }, { id: 12, name: 'December' }
    ];
    years: number[] = [];

    constructor(
        private financeService: FinanceService,
        private newsService: NewsService,
        private studentService: StudentService,
        private teacherService: TeacherService,
        private groupService: GroupService,
        private paymentService: PaymentService
    ) {
        const now = new Date();
        this.selectedMonth = now.getMonth() + 1;
        this.selectedYear = now.getFullYear();

        for (let i = this.selectedYear - 2; i <= this.selectedYear + 1; i++) {
            this.years.push(i);
        }
    }

    ngOnInit() {
        this.loadAll();
    }

    loadAll() {
        this.loadStats();
        this.loadNews();
        this.loadGeneralCounts();
    }

    loadGeneralCounts() {
        forkJoin({
            students: this.studentService.getAll(),
            teachers: this.teacherService.getAll(),
            groups: this.groupService.getAll(),
            unpaid: this.paymentService.getUnpaid()
        }).subscribe({
            next: (data) => {
                this.stats.students = data.students.length;
                this.stats.teachers = data.teachers.length;
                this.stats.groups = data.groups.length;
                this.stats.unpaidPayments = data.unpaid.length;
            },
            error: (err) => console.error('Error loading general counts:', err)
        });
    }

    loadStats() {
        this.loading = true;
        this.financeService.getStats(this.selectedMonth, this.selectedYear).subscribe({
            next: d => {
                this.financeStats = d;
                this.loading = false;
            },
            error: e => {
                console.error('Finance stats error:', e);
                this.loading = false;
            }
        });
    }

    onDateChange() {
        this.loadStats();
    }

    loadNews() {
        this.newsService.getAll(true).subscribe(d => {
            this.news = d.slice(0, 3);
        });
    }
}
