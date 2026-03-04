export interface TeacherDto {
    id: number;
    fullName: string;
    phoneNumber: string;
    email: string;
    courseId: number;
    courseName: string;
    groupCount: number;
    salaryPercentage: number;
}

export interface CreateTeacherDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    email: string;
    password: string;
    courseId: number;
    salaryPercentage: number;
}

export interface UpdateTeacherDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    email: string;
    courseId: number;
    salaryPercentage: number;
}

export interface TeacherSalaryDto {
    teacherId: number;
    teacherName: string;
    totalLessons: number;
    totalPayments: number;
    amount: number;
}
