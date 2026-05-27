import { ApplicationPermissionResponse } from "./application-permission-response";

export interface ApplicationRoleResponse {
  id: string;
  code: string;
  name: string;
  applicationId: string;
  applicationPermissions: ApplicationPermissionResponse[];
}