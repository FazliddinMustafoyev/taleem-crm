export interface UserDto {
    id: number;
    fullName: string;
    email: string;
    role: number;
}

export interface CreateUserDto {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    role: number;
}

export interface LoginDto {
    email: string;
    password: string;
}
