import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StudentService } from '../../services/student.service';
import { GroupService } from '../../services/group.service';
import { StudentDto, CreateStudentDto, UpdateStudentDto } from '../../models/student.model';
import { GroupDto } from '../../models/group.model';

@Component({
    selector: 'app-students',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './students.component.html',
    styleUrl: './students.component.scss'
})
export class StudentsComponent implements OnInit {
    students: StudentDto[] = [];
    groups: GroupDto[] = [];
    searchTerm = '';
    showForm = false;
    editingId: number | null = null;

    form: CreateStudentDto = { firstName: '', lastName: '', phoneNumber: '', parentName: '', parentPhoneNumber: '', birthDate: '', groupId: 0 };

    constructor(private studentService: StudentService, private groupService: GroupService) { }

    ngOnInit() { this.load(); }

    load() {
        this.studentService.getAll().subscribe(d => this.students = d);
        this.groupService.getAll().subscribe(d => this.groups = d);
    }

    get filtered() {
        if (!this.searchTerm) return this.students;
        const s = this.searchTerm.toLowerCase();
        return this.students.filter(st => st.fullName.toLowerCase().includes(s));
    }

    openCreate() {
        this.editingId = null;
        this.form = { firstName: '', lastName: '', phoneNumber: '', parentName: '', parentPhoneNumber: '', birthDate: '', groupId: 0 };
        this.showForm = true;
    }

    openEdit(st: StudentDto) {
        this.editingId = st.id;
        const parts = st.fullName.split(' ');
        this.form = {
            firstName: parts[0] || '',
            lastName: parts.slice(1).join(' ') || '',
            phoneNumber: st.phoneNumber || '',
            parentName: st.parentName || '',
            parentPhoneNumber: st.parentPhoneNumber || '',
            birthDate: st.dateOfBirth?.split('T')[0] || '',
            groupId: st.groupId
        };
        this.showForm = true;
    }

    save() {
        if (this.editingId) {
            const dto: UpdateStudentDto = {
                firstName: this.form.firstName,
                lastName: this.form.lastName,
                phoneNumber: this.form.phoneNumber,
                parentName: this.form.parentName,
                parentPhoneNumber: this.form.parentPhoneNumber,
                dateOfBirth: this.form.birthDate,
                groupId: this.form.groupId
            };
            this.studentService.update(this.editingId, dto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            this.studentService.create(this.form).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deleteStudent(id: number) {
        if (confirm('Are you sure you want to delete this student?')) {
            this.studentService.delete(id).subscribe({
                next: () => this.load(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete student. They may be linked to other records.');
                }
            });
        }
    }

    getGroupName(id: number): string {
        return this.groups.find(g => g.id === id)?.groupName || '-';
    }

    getStatusText(s: any): string {
        if (s === 0 || s === 'UnPaid') return 'Unpaid';
        if (s === 1 || s === 'PartiallyPaid') return 'Partially Paid';
        if (s === 2 || s === 'Paid') return 'Paid';
        return 'Unknown';
    }
    getStatusClass(s: any): string {
        if (s === 0 || s === 'UnPaid') return 'badge-warn';
        if (s === 1 || s === 'PartiallyPaid') return 'badge-partial';
        if (s === 2 || s === 'Paid') return 'badge-success';
        return '';
    }
}
