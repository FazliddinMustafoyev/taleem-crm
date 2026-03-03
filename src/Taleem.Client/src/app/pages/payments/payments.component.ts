import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PaymentService } from '../../services/payment.service';
import { StudentService } from '../../services/student.service';
import { PaymentDto, CreatePaymentDto, UpdatePaymentDto } from '../../models/payment.model';
import { StudentDto } from '../../models/student.model';

@Component({
    selector: 'app-payments',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './payments.component.html',
    styleUrl: './payments.component.scss'
})
export class PaymentsComponent implements OnInit {
    payments: PaymentDto[] = [];
    students: StudentDto[] = [];
    filter: 'all' | 'unpaid' = 'all';
    showForm = false;
    editingId: number | null = null;

    form: any = { studentId: 0, amount: 0, status: 0, bonus: null };

    constructor(private paymentService: PaymentService, private studentService: StudentService) { }

    ngOnInit() { this.load(); this.studentService.getAll().subscribe(d => this.students = d); }

    load() {
        if (this.filter === 'unpaid') {
            this.paymentService.getUnpaid().subscribe(d => this.payments = d);
        } else {
            this.paymentService.getAll().subscribe(d => this.payments = d);
        }
    }

    setFilter(f: 'all' | 'unpaid') { this.filter = f; this.load(); }

    statusText(s: number): string {
        return ['Unpaid', 'Partially Paid', 'Paid'][s] || 'Unknown';
    }
    statusClass(s: number): string {
        return ['badge-warn', 'badge-partial', 'badge-success'][s] || '';
    }

    openCreate() { this.editingId = null; this.form = { studentId: 0, amount: 0, status: 0, bonus: null }; this.showForm = true; }

    openEdit(p: PaymentDto) {
        this.editingId = p.id;
        this.form = { amount: p.amount, status: p.status, leftAmount: p.leftAmount, bonus: p.bonus };
        this.showForm = true;
    }

    save() {
        if (this.editingId) {
            const dto: UpdatePaymentDto = { amount: this.form.amount, status: this.form.status, leftAmount: this.form.leftAmount, bonus: this.form.bonus };
            this.paymentService.update(this.editingId, dto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            const dto: CreatePaymentDto = { studentId: this.form.studentId, amount: this.form.amount, status: this.form.status, bonus: this.form.bonus };
            this.paymentService.create(dto).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deletePayment(id: number) {
        if (confirm('Delete this payment?')) this.paymentService.delete(id).subscribe(() => this.load());
    }
}
