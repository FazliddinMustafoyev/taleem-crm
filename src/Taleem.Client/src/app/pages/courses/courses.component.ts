import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CourseService } from '../../services/course.service';
import { CourseDto, CreateCourseDto } from '../../models/course.model';

@Component({
    selector: 'app-courses',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './courses.component.html',
    styleUrl: './courses.component.scss'
})
export class CoursesComponent implements OnInit {
    courses: CourseDto[] = [];
    showForm = false;
    editingId: number | null = null;
    formName = '';

    constructor(private courseService: CourseService) { }

    ngOnInit() { this.load(); }

    load() { this.courseService.getAll().subscribe(d => this.courses = d); }

    openCreate() { this.editingId = null; this.formName = ''; this.showForm = true; }

    openEdit(c: CourseDto) { this.editingId = c.id; this.formName = c.courseName; this.showForm = true; }

    save() {
        const dto: CreateCourseDto = { courseName: this.formName };
        if (this.editingId) {
            this.courseService.update(this.editingId, dto).subscribe(() => { this.showForm = false; this.load(); });
        } else {
            this.courseService.create(dto).subscribe(() => { this.showForm = false; this.load(); });
        }
    }

    deleteCourse(id: number) {
        if (confirm('Delete this course?')) {
            this.courseService.delete(id).subscribe({
                next: () => this.load(),
                error: (err) => {
                    console.error(err);
                    alert('Could not delete course. It may be linked to other records.');
                }
            });
        }
    }
}
