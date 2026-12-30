import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { HomePartnersComponent } from './home-partners.component';
import { environment } from '../../../../../../environments/environment';

describe('HomePartnersComponent', () => {
  let fixture: ComponentFixture<HomePartnersComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HomePartnersComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(HomePartnersComponent);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should hide section when no partners are published', () => {
    fixture.detectChanges();
    httpMock.match(req => req.url.includes('/site-settings/')).forEach(r => r.flush({ showPartners: true }));
    const req = httpMock.expectOne(`${environment.apiUrl}/partners`);
    req.flush([]);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.partners-section')).toBeNull();
  });

  it('should render continuous 3D orbit when 3+ partners exist and never render visit website button', () => {
    fixture.detectChanges();
    httpMock.match(req => req.url.includes('/site-settings/')).forEach(r => r.flush({ showPartners: true }));
    const req = httpMock.expectOne(`${environment.apiUrl}/partners`);
    req.flush([
      { id: '1', name: 'Alpha Cloud', tagEn: 'Cloud Partner', tagAr: 'شريك سحابي', logoUrl: 'https://example.com/a.svg', displayOrder: 1, isPublished: true, createdAtUtc: '' },
      { id: '2', name: 'Beta AI', tagEn: 'Tech Partner', tagAr: 'شريك تقني', logoUrl: '', displayOrder: 2, isPublished: true, createdAtUtc: '' },
      { id: '3', name: 'Gamma Sec', tagEn: 'Strategic', tagAr: 'استراتيجي', logoUrl: 'https://example.com/g.svg', displayOrder: 3, isPublished: true, createdAtUtc: '' }
    ]);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelectorAll('.partner-3d-card').length).toBe(3);
    expect(fixture.nativeElement.querySelector('.partners-3d-stage.is-carousel')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('.partner-initial')?.textContent?.trim()).toBe('B');
    expect(fixture.nativeElement.querySelector('.partner-visit-link')).toBeNull();
    expect(fixture.nativeElement.querySelector('.partners-eyebrow-pill')).toBeNull();

    const comp = fixture.componentInstance;
    expect(comp.activeIndex()).toBe(0);
    comp.next();
    expect(comp.activeIndex()).toBe(1);
    comp.prev();
    expect(comp.activeIndex()).toBe(0);
    comp.ngOnDestroy();
  });
});
