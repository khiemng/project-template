import { ApplicationRoleResponse } from "./application-role-response";

export interface ApplicationResponse {
  id: string;
  name: string;
  code: string;
  applicationRoles: ApplicationRoleResponse[];
}