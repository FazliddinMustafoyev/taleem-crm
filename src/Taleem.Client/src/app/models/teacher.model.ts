export interface TeacherDto {
    id: number;
    fullName: string;
    phoneNumber: string;
    email: string;
    courseId: number;
    courseName: string;
    groupCount: number;
}

export interface CreateTeacherDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    email: string;
    password: string;
    courseId: number;
}

export interface UpdateTeacherDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    email: string;
    courseId: number;
}
