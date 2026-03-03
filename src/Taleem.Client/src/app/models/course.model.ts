export interface CourseDto {
    id: number;
    courseName: string;
    teacherCount: number;
    groupCount: number;
}

export interface CreateCourseDto {
    courseName: string;
}

export interface UpdateCourseDto {
    courseName: string;
}
