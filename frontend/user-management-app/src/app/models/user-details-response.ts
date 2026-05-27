export interface UserDetailsResponse {
    id: string;
    userName: string;
    email?: string;
    firstName?: string;
    lastName?: string;
    roleIds?: string[];
}
