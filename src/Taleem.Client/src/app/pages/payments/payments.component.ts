import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PaymentService } from '../../services/payment.service';
import { StudentService } from '../../services/student.service';
import { GroupService } from '../../services/group.service';
import { PaymentDto, CreatePaymentDto, UpdatePaymentDto } from '../../models/payment.model';
import { StudentDto } from '../../models/student.model';
import { GroupDto } from '../../models/group.model';

@Component({
    selector: 'app-payments',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './payments.component.html',
    styleUrl: './payments.component.scss'
})
export class PaymentsComponent implements OnInit {
    payments: PaymentDto[] = [];
    allStudents: StudentDto[] = [];
    filteredStudents: StudentDto[] = [];
    groups: GroupDto[] = [];

    filter: 'all' | 'unpaid' | 'paid' = 'all';
    selectedGroupFilter: number = 0;
    showForm = false;
    editingId: number | null = null;
    isSending = false;

    form: any = {
        groupId: 0,
        studentId: 0,
        amount: 0,
        status: 2, // Default to Paid
        bonus: null,
        forMonth: new Date().toISOString().substring(0, 7) // Store as YYYY-MM
    };

    constructor(
        private paymentService: PaymentService,
        private studentService: StudentService,
        private groupService: GroupService
    ) { }

    ngOnInit() {
        this.load();
        this.studentService.getAll().subscribe(d => this.allStudents = d);
        this.groupService.getAll().subscribe(d => this.groups = d);
    }

    load() {
        this.paymentService.getAll().subscribe(d => {
            let list = d;

            // Status filter
            if (this.filter === 'unpaid') {
                list = list.filter(p => String(p.status) === '0' || String(p.status) === 'UnPaid');
            } else if (this.filter === 'paid') {
                list = list.filter(p => String(p.status) === '2' || String(p.status) === 'Paid');
            }

            // Group filter
            if (this.selectedGroupFilter > 0) {
                list = list.filter(p => {
                    const student = this.allStudents.find(s => s.id === p.studentId);
                    return student?.groupId === Number(this.selectedGroupFilter);
                });
            }

            this.payments = list;
        });
    }

    setFilter(f: 'all' | 'unpaid' | 'paid') { this.filter = f; this.load(); }

    onGroupChange() {
        const gid = Number(this.form.groupId);
        if (gid === 0) {
            this.filteredStudents = [];
        } else {
            // Check if backend supports filtering students by group, 
            // if not we filter locally if student has groupId
            this.filteredStudents = this.allStudents.filter(s => s.groupId === gid);
        }
        this.form.studentId = 0;
    }

    statusText(s: any): string {
        if (s === 0 || s === 'UnPaid') return 'Unpaid';
        if (s === 1 || s === 'PartiallyPaid') return 'Partially Paid';
        if (s === 2 || s === 'Paid') return 'Paid';
        return 'Unknown';
    }
    statusClass(s: any): string {
        if (s === 0 || s === 'UnPaid') return 'badge-warn';
        if (s === 1 || s === 'PartiallyPaid') return 'badge-partial';
        if (s === 2 || s === 'Paid') return 'badge-success';
        return '';
    }

    openCreate() {
        this.editingId = null;
        this.form = {
            groupId: 0,
            studentId: 0,
            amount: 0,
            status: 2,
            bonus: null,
            forMonth: new Date().toISOString().substring(0, 7)
        };
        this.filteredStudents = [];
        this.showForm = true;
    }

    openEdit(p: PaymentDto) {
        this.editingId = p.id;
        const student = this.allStudents.find(s => s.id === p.studentId);
        this.form = {
            groupId: student?.groupId || 0,
            studentId: p.studentId,
            amount: p.amount,
            status: p.status,
            leftAmount: p.leftAmount,
            bonus: p.bonus,
            forMonth: p.forMonth ? p.forMonth.substring(0, 7) : new Date().toISOString().substring(0, 7)
        };
        if (this.form.groupId) {
            this.filteredStudents = this.allStudents.filter(s => s.groupId === Number(this.form.groupId));
        }
        this.showForm = true;
    }

    save() {
        const forMonthDate = this.form.forMonth ? `${this.form.forMonth}-01` : null;

        if (this.editingId) {
            const dto: UpdatePaymentDto = {
                studentId: Number(this.form.studentId),
                amount: this.form.amount,
                status: Number(this.form.status),
                leftAmount: this.form.leftAmount,
                bonus: this.form.bonus,
                forMonth: forMonthDate
            };
            this.paymentService.update(this.editingId, dto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            const dto: CreatePaymentDto = {
                studentId: Number(this.form.studentId),
                amount: this.form.amount,
                status: Number(this.form.status),
                bonus: this.form.bonus,
                forMonth: forMonthDate
            };
            this.paymentService.create(dto).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deletePayment(id: number) {
        if (confirm('Delete this payment?')) {
            this.paymentService.delete(id).subscribe({
                next: () => this.load(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete payment record.');
                }
            });
        }
    }

    sendReminders() {
        if (confirm('Verify: Send SMS reminders to all students with unpaid fees for this month?')) {
            this.isSending = true;
            this.paymentService.sendReminders().subscribe({
                next: (res) => {
                    this.isSending = false;
                    alert(res.message || 'Reminders sent successfully!');
                },
                error: (err) => {
                    this.isSending = false;
                    console.error(err);
                    alert('Failed to send reminders. Please check your notification service.');
                }
            });
        }
    }
}
