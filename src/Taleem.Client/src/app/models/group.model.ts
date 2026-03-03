export interface GroupDto {
    id: number;
    groupName: string;
    courseId: number;
    courseName: string;
    teacherId: number;
    teacherName: string;
    studentCount: number;
    startDate: string;
    endDate: string;
}

export interface CreateGroupDto {
    groupName: string;
    courseId: number;
    teacherId: number;
    startDate: string;
    endDate: string;
}

export interface UpdateGroupDto {
    groupName: string;
    courseId: number;
    teacherId: number;
    startDate: string;
    endDate: string;
}
