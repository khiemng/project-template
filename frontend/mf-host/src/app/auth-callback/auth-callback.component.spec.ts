import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';

import { AuthCallbackComponent } from './auth-callback.component';

describe('AuthCallbackComponent', () => {
  let component: AuthCallbackComponent;
  let fixture: ComponentFixture<AuthCallbackComponent>;
  let oauthService: jasmine.SpyObj<OAuthService>;
  let router: jasmine.SpyObj<Router>;

  beforeEach(async () => {
    oauthService = jasmine.createSpyObj<OAuthService>('OAuthService', [
      'tryLoginCodeFlow',
      'hasValidAccessToken',
      'getIdentityClaims',
      'loadUserProfile',
    ]);
    router = jasmine.createSpyObj<Router>('Router', ['navigate']);

    oauthService.tryLoginCodeFlow.and.resolveTo();
    oauthService.hasValidAccessToken.and.returnValue(true);
    oauthService.getIdentityClaims.and.returnValue({ sub: 'user-1' });
    oauthService.loadUserProfile.and.resolveTo({});

    await TestBed.configureTestingModule({
      imports: [AuthCallbackComponent],
      providers: [
        { provide: OAuthService, useValue: oauthService },
        { provide: Router, useValue: router },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AuthCallbackComponent);
    component = fixture.componentInstance;
  });

  it('should exchange the auth code and navigate home when token is valid', async () => {
    await component.ngOnInit();

    expect(oauthService.tryLoginCodeFlow).toHaveBeenCalled();
    expect(router.navigate).toHaveBeenCalledWith(['']);
  });

  it('should load the user profile when access token exists but claims are missing', async () => {
    oauthService.getIdentityClaims.and.returnValue(null as unknown as Record<string, unknown>);

    await component.ngOnInit();

    expect(oauthService.loadUserProfile).toHaveBeenCalled();
    expect(router.navigate).toHaveBeenCalledWith(['']);
  });

  it('should load the user profile when claims exist but permissions are missing', async () => {
    oauthService.getIdentityClaims.and.returnValue({ sub: 'user-1' } as Record<string, unknown>);

    await component.ngOnInit();

    expect(oauthService.loadUserProfile).toHaveBeenCalled();
    expect(router.navigate).toHaveBeenCalledWith(['']);
  });

  it('should navigate to access denied when the callback does not yield a token', async () => {
    oauthService.hasValidAccessToken.and.returnValue(false);

    await component.ngOnInit();

    expect(router.navigate).toHaveBeenCalledWith(['access-denied']);
  });
});