export interface RoomGroupDto {
    id: number;
    groupName: string;
    startTime?: string;
    endTime?: string;
    daysOfWeek?: string;
}

export interface RoomDto {
    id: number;
    name: string;
    capacity: number;
    description?: string;
    groups: RoomGroupDto[];
}

export interface CreateRoomDto {
    name: string;
    capacity: number;
    description?: string;
}

export interface UpdateRoomDto extends CreateRoomDto {
}
