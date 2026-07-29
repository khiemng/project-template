import { Component, inject, OnInit, signal, ViewEncapsulation } from '@angular/core';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { UserService } from '../../../services/user.service';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormGroup,
} from '@angular/forms';
import { CreateUpdateUserRequest } from '../../../models/create-update-user-request';
import { RbacService } from '../../../services/rbac.service';
import { RoleResponse } from '../../../models/role-response';
import { RoleAssignmentTree } from '../../../models/role-assignment-tree';
import { emitAlert } from '../../../shared/services/alert-client.service';
import { ALERT_TYPE } from '@khiemng/mf-alert-contract';
import { SharedAuthService } from 'mf-host/SharedAuthService';
import { hasUserManagementWriteAccess } from '../../../shared/helpers/user-management-access';

const ROLE_PREFIX = 'role_';
const PERMISSION_PREFIX = 'permission_';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './user-form.component.html',
  styleUrl: './user-form.component.scss',
  encapsulation: ViewEncapsulation.None
})
export class UserFormComponent implements OnInit {

  userId?: string;
  userForm: FormGroup;
  isSaving = false;
  fb = inject(FormBuilder);
  userService = inject(UserService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  rbacService = inject(RbacService);
  roles: RoleResponse[] = [];
  selectedRoleIds: string[] = [];
  roleTree: RoleAssignmentTree[] = [];
  expandedNodeIds = signal<string[]>([]);
  selectedRole: RoleAssignmentTree | null = null;
  userPermissionIds: string[] = [];
  canManageUsers = false;
  sharedAuthService = inject(SharedAuthService);

  constructor() {
    this.userForm = this.fb.group({
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      lastName: [''],
      firstName: [''],
    });
  }

  ngOnInit() {
    this.loadAccess();
    this.userId = this.route.snapshot.paramMap.get('id') || undefined;
    if (this.userId) {
      this.getUserDetails(this.userId);
    }
    this.loadRoles();
  }

  isRoleAssigned(node: { id: string } | RoleAssignmentTree): boolean {
    return this.selectedRoleIds.includes(node.id);
  }

  submit() {
    if (!this.canManageUsers) {
      return;
    }

    if (this.userForm.invalid) {
      this.userForm.markAllAsTouched();
      return;
    }
    this.isSaving = false;

    const roleIds = this.selectedRoleIds.map(id =>
      id.startsWith(ROLE_PREFIX) ? id.replace(new RegExp(`^${ROLE_PREFIX}`), '') : id
    );

    const payload: CreateUpdateUserRequest = {
      ...(this.userId && { id: this.userId }),
      userName: this.userForm.value.userName,
      email: this.userForm.value.email,
      firstName: this.userForm.value.firstName,
      lastName: this.userForm.value.lastName,
      roleIds: roleIds,
    };

    if (this.userId) {
      this.updateUser(payload);
    } else {
      this.createUser(payload);
    }
  }

  private createUser(payload: CreateUpdateUserRequest) {
    this.userService.create(payload).subscribe({
      next: (res) => {
        this.isSaving = false;
        emitAlert({
          type: ALERT_TYPE.SUCCESS,
          message: res.message,
        });
      },
      error: (res) => {
        this.isSaving = false;
        emitAlert({
          type: ALERT_TYPE.ERROR,
          message: res.message,
        });
      },
    });
  }

  private updateUser(payload: CreateUpdateUserRequest) {
    this.userService.update(this.userId!, payload).subscribe({
      next: (res) => {
        this.isSaving = false;
        emitAlert({
          type: ALERT_TYPE.SUCCESS,
          message: res.message,
        });
      },
      error: (res) => {
        this.isSaving = false;
        emitAlert({
          type: ALERT_TYPE.ERROR,
          message: res.message,
        });
      },
    });
  }

  isExpanded(node: RoleAssignmentTree): boolean {
    return this.expandedNodeIds().includes(node.id);
  }

  toggleExpand(node: RoleAssignmentTree, event?: Event) {
    event?.stopPropagation();
    this.expandedNodeIds.update(ids =>
      ids.includes(node.id)
        ? ids.filter(x => x !== node.id)
        : [...ids, node.id]
    );
  }

  isRole(node: RoleAssignmentTree): boolean {
    return node.id.startsWith(ROLE_PREFIX);
  }

  isPermission(node: RoleAssignmentTree): boolean {
    return node.id.startsWith(PERMISSION_PREFIX);
  }

  toggleRole(node: RoleAssignmentTree) {
    if (!this.canManageUsers) {
      return;
    }

    const index = this.selectedRoleIds.indexOf(node.id);
    if (index > -1) {
      this.selectedRoleIds.splice(index, 1);
    } else {
      this.selectedRoleIds.push(node.id);
    }
  }

  onExpandKeydown(node: RoleAssignmentTree, event: KeyboardEvent) {
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      this.toggleExpand(node);
    }
  }

  openPermissionModal(role: RoleAssignmentTree) {
    this.selectedRole = role;
    const modal = new (window.bootstrap!).Modal(
      document.getElementById('permissionModal') as HTMLElement
    );
    modal.show();
  }

  isPermissionChecked(node: RoleAssignmentTree): boolean {
    return this.userPermissionIds.includes(node.id);
  }

  private loadAccess() {
    this.sharedAuthService.getIdentityClaims().subscribe(claims => {
      this.canManageUsers = hasUserManagementWriteAccess(claims);

      if (!this.canManageUsers) {
        this.userForm.disable({ emitEvent: false });
      }
    });
  }

  private loadRoles() {
    this.rbacService.getRoles().subscribe({
      next: res => {
        this.roleTree = res.data;
        // Expand all nodes by default
        const collectIds = (nodes: RoleAssignmentTree[]): string[] =>
          nodes.reduce(
            (ids, node) => [
              ...ids,
              node.id,
              ...(node.children ? collectIds(node.children) : [])
            ],
            [] as string[]
          );
        this.expandedNodeIds.set(collectIds(this.roleTree));
      },
      error: () => this.roleTree = []
    });
  }

  private getUserDetails(userId: string) {
    this.userService.getUserDetails(userId).subscribe({
      next: res => {
        const user = res.data;
        this.userForm.patchValue({
          userName: user.userName,
          email: user.email,
          firstName: user.firstName,
          lastName: user.lastName,
        });
        this.selectedRoleIds = (user.roleIds ?? []).map(id => `${ROLE_PREFIX}${id}`);
      }
    });
  }
}
