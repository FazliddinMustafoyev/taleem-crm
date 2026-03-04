import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FinanceService } from '../../services/finance.service';
import { TeacherService } from '../../services/teacher.service';
import { NewsService } from '../../services/news.service';
import { Expense, TeacherAdvance } from '../../models/finance.model';
import { TeacherDto } from '../../models/teacher.model';
import { News } from '../../models/news.model';

@Component({
    selector: 'app-finance',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './finance.component.html',
    styleUrl: './finance.component.scss'
})
export class FinanceComponent implements OnInit {
    expenses: Expense[] = [];
    advances: TeacherAdvance[] = [];
    teachers: TeacherDto[] = [];
    news: News[] = [];
    errorMessage = '';

    newExpense: Expense = {
        title: '',
        amount: 0,
        expenseDate: new Date().toISOString().split('T')[0],
        category: 'Electricity'
    };

    newAdvance: TeacherAdvance = {
        teacherId: 0,
        amount: 0,
        advanceDate: new Date().toISOString().split('T')[0],
        description: ''
    };

    newNews: News = {
        title: '',
        content: '',
        imageUrl: '',
        isPublished: true,
        publishedAt: new Date().toISOString()
    };

    activeTab: 'expenses' | 'advances' | 'news' = 'expenses';
    categories = ['Electricity', 'Rent', 'Water', 'Internet', 'Office Supplies', 'Maintenance', 'Other'];

    constructor(
        private financeService: FinanceService,
        private teacherService: TeacherService,
        private newsService: NewsService
    ) { }

    ngOnInit() {
        this.loadData();
    }

    loadData() {
        this.errorMessage = '';
        this.financeService.getExpenses().subscribe({
            next: d => this.expenses = d,
            error: e => { console.error('Expenses load error:', e); this.errorMessage = 'Failed to load expenses'; }
        });
        this.financeService.getAdvances().subscribe({
            next: d => this.advances = d,
            error: e => { console.error('Advances load error:', e); this.errorMessage = 'Failed to load advances'; }
        });
        this.teacherService.getAll().subscribe(d => this.teachers = d);
        this.newsService.getAll(false).subscribe(d => this.news = d);
    }

    setTab(tab: 'expenses' | 'advances' | 'news') {
        this.activeTab = tab;
    }

    addExpense() {
        if (!this.newExpense.title || this.newExpense.amount <= 0) return;
        this.financeService.createExpense(this.newExpense).subscribe({
            next: () => {
                this.loadData();
                this.newExpense = {
                    title: '',
                    amount: 0,
                    expenseDate: new Date().toISOString().split('T')[0],
                    category: 'Electricity'
                };
            },
            error: e => { console.error('Create expense error:', e); alert('Error creating expense'); }
        });
    }

    deleteExpense(id: number | undefined) {
        if (!id) return;
        if (confirm('Are you sure you want to delete this expense?')) {
            this.financeService.deleteExpense(id).subscribe(() => this.loadData());
        }
    }

    addAdvance() {
        // Ensure teacherId is a number
        const teacherId = Number(this.newAdvance.teacherId);
        if (teacherId <= 0 || this.newAdvance.amount <= 0) {
            alert('Please select a teacher and enter a valid amount');
            return;
        }

        const payload = { ...this.newAdvance, teacherId };
        console.log('Sending advance payload:', payload);

        this.financeService.createAdvance(payload).subscribe({
            next: (res) => {
                console.log('Advance created successfully:', res);
                this.loadData();
                this.newAdvance = {
                    teacherId: 0,
                    amount: 0,
                    advanceDate: new Date().toISOString().split('T')[0],
                    description: ''
                };
            },
            error: e => {
                console.error('Create advance error:', e);
                alert('Error creating advance. Check console for details.');
            }
        });
    }

    deleteAdvance(id: number | undefined) {
        if (!id) return;
        if (confirm('Are you sure you want to delete this advance?')) {
            this.financeService.deleteAdvance(id).subscribe(() => this.loadData());
        }
    }

    addNews() {
        if (!this.newNews.title || !this.newNews.content) return;
        this.newsService.create(this.newNews).subscribe(() => {
            this.loadData();
            this.newNews = {
                title: '',
                content: '',
                imageUrl: '',
                isPublished: true,
                publishedAt: new Date().toISOString()
            };
        });
    }

    deleteNews(id: number | undefined) {
        if (!id) return;
        if (confirm('Are you sure you want to delete this news?')) {
            this.newsService.delete(id).subscribe(() => this.loadData());
        }
    }
}
