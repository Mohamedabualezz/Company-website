import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { App } from './app';

@Component({ selector: 'test-home-stub', standalone: true, template: '<p>Home stub</p>' })
class HomeStubComponent {}

@Component({ selector: 'test-admin-stub', standalone: true, template: '<p>Admin stub</p>' })
class AdminStubComponent {}

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([
          { path: '', component: HomeStubComponent },
          { path: 'admin', component: AdminStubComponent }
        ])
      ]
    }).compileComponents();
  });

  it('should create the root app component', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should show brand loader until initial hero settings load, and hide footer until navigation resolves', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('app-brand-loader')).toBeTruthy();
    expect(fixture.nativeElement.querySelector('app-header')).toBeNull();
    expect(fixture.nativeElement.querySelector('app-footer')).toBeNull();

    fixture.componentInstance.siteHero.initialLoaded.set(true);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('app-brand-loader')).toBeNull();
    expect(fixture.nativeElement.querySelector('app-footer')).toBeNull();

    const router = TestBed.inject(Router);
    await router.navigateByUrl('/');
    fixture.detectChanges();

    expect(fixture.componentInstance.isRouteResolved()).toBe(true);
    expect(fixture.componentInstance.isHomeRoute()).toBe(true);
    expect(fixture.componentInstance.isAdminRoute()).toBe(false);
    expect(fixture.nativeElement.querySelector('app-footer')).toBeTruthy();
  });

  it('should switch to admin layout without public header or footer on /admin', async () => {
    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/admin');
    fixture.detectChanges();

    expect(fixture.componentInstance.isAdminRoute()).toBe(true);
    expect(fixture.componentInstance.isHomeRoute()).toBe(false);
    expect(fixture.nativeElement.querySelector('app-header')).toBeNull();
    expect(fixture.nativeElement.querySelector('app-footer')).toBeNull();
  });
});
