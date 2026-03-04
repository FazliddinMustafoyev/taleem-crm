export interface StudentDto {
    id: number;
    fullName: string;
    dateOfBirth: string;
    groupId: number;
    paymentStatus: number;
}

export interface CreateStudentDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    birthDate: string;
    groupId: number;
}

export interface UpdateStudentDto {
    firstName: string;
    lastName: string;
    phoneNumber: string;
    dateOfBirth: string;
    groupId: number;
}
