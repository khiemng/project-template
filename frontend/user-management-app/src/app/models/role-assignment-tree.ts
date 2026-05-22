export interface RoleAssignmentTree {
    id: string;
    name: string;
    children: RoleAssignmentTree[] | null;
    description: string | null;
}
