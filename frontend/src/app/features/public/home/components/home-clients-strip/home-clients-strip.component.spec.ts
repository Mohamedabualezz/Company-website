import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { HomeClientsStripComponent } from './home-clients-strip.component';
import { environment } from '../../../../../../environments/environment';

describe('HomeClientsStripComponent', () => {
  let fixture: ComponentFixture<HomeClientsStripComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HomeClientsStripComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(HomeClientsStripComponent);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should hide the strip when no clients are published', () => {
    fixture.detectChanges();
    const req = httpMock.expectOne(`${environment.apiUrl}/clients`);
    req.flush([]);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.clients-strip-section')).toBeNull();
  });

  it('should render published client logos sorted by displayOrder and hide broken ones', () => {
    fixture.detectChanges();
    const req = httpMock.expectOne(`${environment.apiUrl}/clients`);
    req.flush([
      { id: '2', name: 'Beta Co', logoUrl: 'https://example.com/beta.png', websiteUrl: 'https://beta.example.com', displayOrder: 2, isPublished: true, createdAtUtc: '' },
      { id: '1', name: 'Alpha Co', logoUrl: 'https://example.com/alpha.png', websiteUrl: 'javascript:alert(1)', displayOrder: 1, isPublished: true, createdAtUtc: '' }
    ]);
    fixture.detectChanges();

    const imgs = fixture.nativeElement.querySelectorAll('.client-logo-img') as NodeListOf<HTMLImageElement>;
    expect(imgs.length).toBe(2);
    expect(imgs[0].alt).toBe('Alpha Co');
    expect(imgs[1].alt).toBe('Beta Co');

    // Unsafe javascript: URL should NOT render as an anchor
    const links = fixture.nativeElement.querySelectorAll('a.client-logo-link');
    expect(links.length).toBe(1);
    expect(links[0].getAttribute('href')).toBe('https://beta.example.com');

    // Trigger error on first logo -> should disappear
    fixture.componentInstance.onLogoError('1');
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelectorAll('.client-logo-img').length).toBe(1);
  });
});
