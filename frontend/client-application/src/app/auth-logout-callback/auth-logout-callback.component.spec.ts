import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OAuthService } from 'angular-oauth2-oidc';

import { AuthLogoutCallbackComponent } from './auth-logout-callback.component';

describe('AuthLogoutCallbackComponent', () => {
  let component: AuthLogoutCallbackComponent;
  let fixture: ComponentFixture<AuthLogoutCallbackComponent>;
  let oauthService: jasmine.SpyObj<OAuthService>;

  beforeEach(async () => {
    oauthService = jasmine.createSpyObj<OAuthService>('OAuthService', ['initCodeFlow']);

    await TestBed.configureTestingModule({
      imports: [AuthLogoutCallbackComponent],
      providers: [
        { provide: OAuthService, useValue: oauthService }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AuthLogoutCallbackComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should redirect to login when login is clicked', () => {
    component.login();

    expect(oauthService.initCodeFlow).toHaveBeenCalled();
  });
});
