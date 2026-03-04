export interface AttendanceDto {
    id: number;
    studentId: number;
    studentName: string;
    groupId: number;
    groupName: string;
    lessonDate: string;
    isPresent: boolean;
    isLate: boolean;
}

export interface CreateAttendanceDto {
    studentId: number;
    groupId: number;
    lessonDate: string;
    isPresent: boolean;
    isLate: boolean;
}

export interface BulkAttendanceDto {
    groupId: number;
    lessonDate: string;
    students: StudentAttendanceDto[];
}

export interface StudentAttendanceDto {
    studentId: number;
    isPresent: boolean;
    isLate: boolean;
}
