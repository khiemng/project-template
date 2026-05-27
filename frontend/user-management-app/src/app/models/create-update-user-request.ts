export interface CreateUpdateUserRequest {
  userName: string;
  email?: string;
  firstName?: string;
  lastName?: string;
  roleIds?: string[];
}
