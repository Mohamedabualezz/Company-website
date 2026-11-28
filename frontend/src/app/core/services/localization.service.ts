import { Injectable, signal, computed, effect } from '@angular/core';

export type Language = 'en' | 'ar';

export interface Translations {
  // Navigation
  nav_home: string;
  nav_services: string;
  nav_projects: string;
  nav_contact: string;
  nav_start_project: string;
  nav_brand_tag: string;

  // Hero Section
  hero_eyebrow: string;
  hero_title: string;
  hero_subtitle: string;
  hero_cta_start: string;
  hero_cta_explore: string;
  hero_cta_consultation: string;
  hero_hl_reliable: string;
  hero_hl_performance: string;
  hero_hl_scalable: string;
  hero_hl_support: string;

  // Trust Section
  trust_statement: string;
  trust_stat1_label: string;
  trust_stat2_label: string;
  trust_stat3_label: string;
  trust_stat4_label: string;

  // Home Services Section
  services_section_tag: string;
  services_section_title: string;
  services_section_desc: string;
  services_card_cta: string;

  // Home Process Section
  process_section_tag: string;
  process_section_title: string;
  process_section_desc: string;
  process_step1_title: string;
  process_step1_desc: string;
  process_step2_title: string;
  process_step2_desc: string;
  process_step3_title: string;
  process_step3_desc: string;
  process_step4_title: string;
  process_step4_desc: string;
  process_step5_title: string;
  process_step5_desc: string;

  // Home Portfolio Preview & Testimonials
  portfolio_preview_tag: string;
  portfolio_preview_title: string;
  portfolio_preview_desc: string;
  portfolio_view_all: string;
  testimonials_tag: string;
  testimonials_title: string;

  // Global CTA Banner
  cta_banner_title: string;
  cta_banner_sub: string;
  cta_banner_btn: string;

  // Services Page
  services_page_tag: string;
  services_page_title: string;
  services_page_sub: string;
  services_core_deliverables: string;
  services_key_stack: string;
  services_arch_focus: string;
  services_inquire_btn: string;
  services_request_service: string;
  services_request_quote: string;
  services_direct_form_title: string;
  services_direct_form_sub: string;
  services_form_service_label: string;
  services_form_name_label: string;
  services_form_name_placeholder: string;
  services_form_email_label: string;
  services_form_email_placeholder: string;
  services_form_phone_label: string;
  services_form_phone_placeholder: string;
  services_form_desc_label: string;
  services_form_desc_placeholder: string;
  services_form_submit_btn: string;
  services_form_submitting: string;
  services_form_success_title: string;
  services_form_success_desc: string;
  services_form_another_btn: string;
  services_erp_suite_title: string;
  services_erp_suite_sub: string;
  services_highlights_title: string;

  // Contact Page
  contact_page_tag: string;
  contact_page_title: string;
  contact_page_sub: string;
  contact_direct_channels: string;
  contact_direct_desc: string;
  contact_official_inquiries: string;
  contact_whatsapp_direct: string;
  contact_operating_hours: string;
  contact_operating_val: string;
  contact_consultation_badge: string;
  contact_consultation_title: string;
  contact_consultation_desc: string;
  contact_whatsapp_btn: string;
  contact_email_btn: string;
  contact_builder_badge: string;
  contact_builder_title: string;
  contact_builder_desc: string;
  contact_builder_btn: string;
  contact_form_title: string;
  contact_form_desc: string;
  contact_full_name: string;
  contact_email: string;
  contact_phone: string;
  contact_phone_hint: string;
  contact_subject: string;
  contact_message: string;
  contact_send_btn: string;
  contact_sending: string;
  contact_success_title: string;
  contact_success_desc: string;
  contact_send_another: string;

  // Projects Page
  projects_page_tag: string;
  projects_page_title: string;
  projects_page_sub: string;
  projects_filter_all: string;
  projects_filter_web: string;
  projects_filter_mobile: string;
  projects_filter_ai: string;
  projects_filter_saas: string;
  projects_filter_erp: string;
  projects_view_study: string;
  projects_visit_website: string;
  projects_loading: string;
  projects_empty_title: string;
  projects_empty_desc: string;
  projects_retry: string;

  // Project Detail Page
  detail_back: string;
  detail_overview: string;
  detail_challenge: string;
  detail_solution: string;
  detail_tech_used: string;
  detail_results: string;
  detail_live_url: string;
  detail_cta_title: string;
  detail_cta_desc: string;
  detail_cta_btn: string;

  // Project Builder
  builder_page_tag: string;
  builder_page_title: string;
  builder_page_sub: string;
  builder_step: string;
  builder_of: string;
  builder_step1_name: string;
  builder_step2_name: string;
  builder_step3_name: string;
  builder_step4_name: string;
  builder_step5_name: string;
  builder_step6_name: string;
  builder_step1_title: string;
  builder_step1_desc: string;
  builder_step2_title: string;
  builder_step2_desc: string;
  builder_step3_title: string;
  builder_step3_desc: string;
  builder_step4_title: string;
  builder_step4_desc: string;
  builder_step5_title: string;
  builder_step5_desc: string;
  builder_step6_title: string;
  builder_step6_desc: string;
  builder_btn_back: string;
  builder_btn_next: string;
  builder_btn_submit: string;
  builder_submitting: string;
  builder_conf_tag: string;
  builder_conf_title: string;
  builder_conf_desc: string;
  builder_conf_ref_label: string;
  builder_conf_ref_hint: string;
  builder_conf_summ_title: string;
  builder_conf_home_btn: string;
  builder_conf_another_btn: string;
  builder_services_heading: string;
  builder_services_sub: string;
  builder_other_service_label: string;
  builder_other_service_hint: string;
  builder_other_service_placeholder: string;

  // Footer
  footer_desc: string;
  footer_ready_prod: string;
  footer_enterprise_grade: string;
  footer_our_services: string;
  footer_navigation: string;
  footer_direct_inquiries: string;
  footer_direct_desc: string;
  footer_rights: string;
  footer_tech_stack: string;
}

export const TRANSLATIONS_EN: Translations = {
  // Navigation
  nav_home: 'Home',
  nav_services: 'Services',
  nav_projects: 'Projects',
  nav_contact: 'Contact',
  nav_start_project: 'Start a Project',
  nav_brand_tag: 'ENGINEERING',

  // Hero Section
  hero_eyebrow: 'Software Solutions Company',
  hero_title: 'Custom Software Solutions for Your Business Growth',
  hero_subtitle: 'INVOX is an engineering-first software development company that builds scalable, secure, and innovative digital platforms to help businesses grow, operate smarter, and achieve more.',
  hero_cta_start: 'Start a Project',
  hero_cta_explore: 'View Our Projects',
  hero_cta_consultation: 'Free Consultation',
  hero_hl_reliable: 'Reliable & Secure',
  hero_hl_performance: 'High Performance',
  hero_hl_scalable: 'Scalable Solutions',
  hero_hl_support: 'Ongoing Support',

  // Trust Section
  trust_statement: 'Trusted by businesses to engineer and deploy mission-critical software solutions',
  trust_stat1_label: 'Production Deliveries',
  trust_stat2_label: 'Architecture Uptime',
  trust_stat3_label: 'Engineering Experts',
  trust_stat4_label: 'Client Satisfaction',

  // Home Services Section
  services_section_tag: 'Our Services',
  services_section_title: 'End-to-End Software Engineering Capabilities',
  services_section_desc: 'We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.',
  services_card_cta: 'View Service Details',

  // Home Process Section
  process_section_tag: 'Engineering Methodology',
  process_section_title: 'From Concept to Resilient Production',
  process_section_desc: 'Our disciplined delivery lifecycle ensures absolute clarity, rapid prototyping, strict quality assurance, and zero-downtime deployment.',
  process_step1_title: 'Discovery & Architecture Blueprint',
  process_step1_desc: 'We analyze your commercial goals, define domain boundaries, and draft a strict technical specification and system architecture diagram.',
  process_step2_title: 'UI/UX & Cognitive Ergonomics',
  process_step2_desc: 'Interactive Figma design systems, accessible design tokens, and user flow validation prior to engineering.',
  process_step3_title: 'Agile Full-Stack Engineering',
  process_step3_desc: 'Iterative sprints delivering modular components, high-throughput backend services, clean architecture, and responsive user interfaces.',
  process_step4_title: 'Automated QA & Security Audit',
  process_step4_desc: 'Comprehensive unit, integration, and load testing coupled with rigorous OWASP security and authentication hardening.',
  process_step5_title: 'CI/CD Deployment & Hypercare',
  process_step5_desc: 'Automated deployment pipelines, zero-downtime rollouts, real-time telemetry, and dedicated operational support.',

  // Home Portfolio Preview & Testimonials
  portfolio_preview_tag: 'Featured Work',
  portfolio_preview_title: 'Recent Production Deployments',
  portfolio_preview_desc: 'Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.',
  portfolio_view_all: 'View All Case Studies',
  testimonials_tag: 'Client Partnerships',
  testimonials_title: 'What Enterprise Partners Say',

  // Global CTA Banner
  cta_banner_title: 'Ready to Turn Your Vision Into a Growing Business?',
  cta_banner_sub: 'Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.',
  cta_banner_btn: 'Start Your Project',

  // Services Page
  services_page_tag: 'Specialized Capabilities',
  services_page_title: 'End-to-End Software Engineering Services',
  services_page_sub: 'We specialize in five core software engineering domains, providing the architectural depth, security rigor, and modern UX your business requires to lead.',
  services_core_deliverables: 'Core Capabilities & Deliverables:',
  services_key_stack: 'Key Technology Stack:',
  services_arch_focus: 'ARCHITECTURAL FOCUS',
  services_inquire_btn: 'Request This Service',
  services_request_service: 'Request This Service',
  services_request_quote: 'Request a Quote',
  services_direct_form_title: 'Direct Service & Project Request',
  services_direct_form_sub: 'Select your desired service, provide your specifications, and receive an architectural blueprint and formal estimate within 24 hours.',
  services_form_service_label: 'Selected Service',
  services_form_name_label: 'Full Name',
  services_form_name_placeholder: 'e.g. John Doe / Alexander Wright',
  services_form_email_label: 'Work / Personal Email',
  services_form_email_placeholder: 'name@company.com',
  services_form_phone_label: 'Phone / WhatsApp Number',
  services_form_phone_placeholder: '+20 100 000 0000',
  services_form_desc_label: 'Project Description & Requirements',
  services_form_desc_placeholder: 'Describe your business goals, required modules, target platform, and expected timeline...',
  services_form_submit_btn: 'Submit Service Request',
  services_form_submitting: 'Transmitting Specifications...',
  services_form_success_title: 'Service Request Received Successfully',
  services_form_success_desc: 'Your request has been registered in our central engineering queue. Our technical founders will review your specifications and contact you promptly.',
  services_form_another_btn: 'Submit Another Request',
  services_erp_suite_title: 'Enterprise ERP & Business Systems Suite',
  services_erp_suite_sub: 'Unified modular architecture covering point of sale, accounting, inventory, supply chain, and workforce governance.',
  services_highlights_title: 'Key Architectural Highlights',

  // Contact Page
  contact_page_tag: 'Direct Communication',
  contact_page_title: 'Get in Touch with Our Engineering Team',
  contact_page_sub: 'Whether you have a specific software challenge or wish to explore an architectural blueprint, our partners are ready to assist.',
  contact_direct_channels: 'Direct Engineering Channels',
  contact_direct_desc: 'All inquiries are reviewed directly by our founding software architects within 24 business hours.',
  contact_official_inquiries: 'Official Inquiries',
  contact_whatsapp_direct: 'WhatsApp Direct',
  contact_operating_hours: 'Operating Schedule',
  contact_operating_val: 'Sunday – Thursday, 09:00 – 20:00 Cairo time',
  contact_consultation_badge: 'Direct Founder Desk',
  contact_consultation_title: 'Free Technical Consultation',
  contact_consultation_desc: 'Discuss your project directly with our technical founders. Choose WhatsApp for instant technical chat or email for detailed project scopes.',
  contact_whatsapp_btn: 'Contact Us on WhatsApp',
  contact_email_btn: 'Send Us an Email',
  contact_builder_badge: 'Recommended',
  contact_builder_title: 'Need Detailed Scoping?',
  contact_builder_desc: 'Use our Interactive Project Request Builder to choose your service, outline your technical requirements, and receive an architectural roadmap within 24 hours.',
  contact_builder_btn: 'Open Project Builder',
  contact_form_title: 'Send an Official Message',
  contact_form_desc: 'Fill out the form below and our team will get back to you with architectural feedback.',
  contact_full_name: 'Full Name',
  contact_email: 'Work Email Address',
  contact_phone: 'Phone Number (Optional)',
  contact_phone_hint: 'e.g. +20 100 000 0000',
  contact_subject: 'Subject / Scope',
  contact_message: 'Project Details / Message',
  contact_send_btn: 'Submit Inquiry',
  contact_sending: 'Transmitting...',
  contact_success_title: 'Message Transmitted Successfully',
  contact_success_desc: 'Thank you for reaching out to INVOX. Your message has been routed to our founding architects and we will respond promptly.',
  contact_send_another: 'Send Another Message',

  // Projects Page
  projects_page_tag: 'Case Studies & Deliveries',
  projects_page_title: 'Engineered Software Portfolio',
  projects_page_sub: 'Explore our recent production deliveries across web applications, enterprise ERPs, cloud SaaS, and AI systems.',
  projects_filter_all: 'All Projects',
  projects_filter_web: 'Web Applications',
  projects_filter_mobile: 'Mobile Apps',
  projects_filter_ai: 'AI Solutions',
  projects_filter_saas: 'SaaS Platforms',
  projects_filter_erp: 'ERP & Business',
  projects_view_study: 'View Project',
  projects_visit_website: 'Visit Website',
  projects_loading: 'Loading portfolio projects...',
  projects_empty_title: 'No Projects Found',
  projects_empty_desc: 'No projects are currently published under this category.',
  projects_retry: 'Retry Loading',

  // Project Detail Page
  detail_back: 'Back to Projects',
  detail_overview: 'Project Overview',
  detail_challenge: 'Project Background',
  detail_solution: 'Solution & Value',
  detail_tech_used: 'Key Highlights',
  detail_results: 'Project Results',
  detail_live_url: 'Visit Website',
  detail_cta_title: 'Have a Similar Challenge?',
  detail_cta_desc: 'Let us engineer a custom solution tailored to your performance, scale, and operational requirements.',
  detail_cta_btn: 'Start Your Project',

  // Project Builder
  builder_page_tag: 'PROJECT INQUIRY',
  builder_page_title: 'Start Your Project',
  builder_page_sub: 'Tell us about your technical goals and requirements. Our engineering team will review your project and get back to you within 24 hours.',
  builder_step: 'Step',
  builder_of: 'of',
  builder_step1_name: 'Type',
  builder_step2_name: 'Scope',
  builder_step3_name: 'Complexity',
  builder_step4_name: 'Features',
  builder_step5_name: 'Details',
  builder_step6_name: 'Contact',
  builder_step1_title: 'Select Project Type',
  builder_step1_desc: 'Choose the core architectural format that matches your software vision.',
  builder_step2_title: 'Define Project Scope',
  builder_step2_desc: 'Select the operational breadth and target delivery phase.',
  builder_step3_title: 'Determine Technical Complexity',
  builder_step3_desc: 'Choose the level of architectural sophistication and concurrency needed.',
  builder_step4_title: 'Select Core Capabilities',
  builder_step4_desc: 'Select specific architectural modules and integrations required for your platform.',
  builder_step5_title: 'Project Description & Context',
  builder_step5_desc: 'Share any domain-specific requirements, target users, or existing system integrations.',
  builder_step6_title: 'Your Contact Details',
  builder_step6_desc: 'Provide your details so our engineering partners can reach you with an architectural blueprint.',
  builder_btn_back: 'Previous Step',
  builder_btn_next: 'Continue',
  builder_btn_submit: 'Submit Project Request',
  builder_submitting: 'Submitting Request...',
  builder_conf_tag: 'Request Received',
  builder_conf_title: 'Thank You for Choosing INVOX',
  builder_conf_desc: 'Your project request has been securely registered and assigned directly to our founding engineering partners. We will review your requirements and reach out within 24 hours.',
  builder_conf_ref_label: 'Official Reference Code:',
  builder_conf_ref_hint: 'Please retain this reference number for all direct correspondence with our engineering team.',
  builder_conf_summ_title: 'Project Request Summary',
  builder_conf_home_btn: 'Return to Home',
  builder_conf_another_btn: 'Submit Another Request',
  builder_services_heading: 'Select the Required Service',
  builder_services_sub: 'Choose the service that best fits your project. If you don\'t find what you need, select "Other Services" and tell us more.',
  builder_other_service_label: 'Specify Your Service (Optional)',
  builder_other_service_hint: 'Describe the service you need, such as UI/UX Design, Landing Page, Graphic Design, Automation, etc.',
  builder_other_service_placeholder: 'Describe the service you are looking for...',

  // Footer
  footer_desc: 'INVOX is an engineering-first software development company. We engineer scalable, secure, and innovative digital solutions that drive measurable business growth.',
  footer_ready_prod: 'Ready for Production',
  footer_enterprise_grade: 'Enterprise Grade',
  footer_our_services: 'Our Services',
  footer_navigation: 'Navigation',
  footer_direct_inquiries: 'Direct Inquiries',
  footer_direct_desc: 'Reach our engineering and strategy team directly for consultations:',
  footer_rights: 'INVOX Software Company. All rights reserved.',
  footer_tech_stack: 'Enterprise-Grade Software Solutions'
};

export const TRANSLATIONS_AR: Translations = {
  // Navigation
  nav_home: 'الرئيسية',
  nav_services: 'خدماتنا',
  nav_projects: 'أعمالنا',
  nav_contact: 'تواصل معنا',
  nav_start_project: 'ابدأ مشروعك',
  nav_brand_tag: 'هندسة برمجيات',

  // Hero Section
  hero_eyebrow: 'شركة حلول وهندسة البرمجيات',
  hero_title: 'حلول برمجية مخصصة ومبتكرة لنمو أعمالك',
  hero_subtitle: 'إنفوكس (INVOX) هي شركة تطوير برمجيات تركز على الهندسة المتقدمة، نبني منصات رقمية قابلة للتوسع وآمنة ومبتكرة لمساعدة الشركات على النمو والعمل بكفاءة وتحقيق أهدافها.',
  hero_cta_start: 'ابدأ مشروعك',
  hero_cta_explore: 'شاهد مشاريعنا',
  hero_cta_consultation: 'استشارة مجانية',
  hero_hl_reliable: 'موثوقية وأمان عالي',
  hero_hl_performance: 'أداء فائق السرعة',
  hero_hl_scalable: 'بنية قابلة للتوسع',
  hero_hl_support: 'دعم تقني متواصل',

  // Trust Section
  trust_statement: 'موثوقون من قبل كبرى الشركات لتصميم وهندسة حلول برمجية استراتيجية عالية الاعتمادية',
  trust_stat1_label: 'مشاريع تم تسليمها بنجاح',
  trust_stat2_label: 'استقرار وجاهزية البنية',
  trust_stat3_label: 'مهندسو برمجيات متخصصون',
  trust_stat4_label: 'نسبة رضا الشركاء',

  // Home Services Section
  services_section_tag: 'مجالات اختصاصنا',
  services_section_title: 'خدمات متكاملة في هندسة وتطوير البرمجيات',
  services_section_desc: 'نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محولين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.',
  services_card_cta: 'تفاصيل الخدمة',

  // Home Process Section
  process_section_tag: 'منهجيتنا الهندسية',
  process_section_title: 'من الفكرة حتى الإطلاق التشغيلي الكامل',
  process_section_desc: 'نتبع دورة تطوير صارمة ومنهجية تضمن الوضوح التام، والنمذجة السريعة، وضمان الجودة الشامل، والإطلاق السلس دون انقطاع.',
  process_step1_title: 'الاستكشاف ومخطط البنية المعمارية',
  process_step1_desc: 'نحلل متطلبات عملك، ونحدد نطاق النظام، ونرسم المخطط المعماري الهندسي التفصيلي للمشروع.',
  process_step2_title: 'تصميم الواجهات وتجربة المستخدم',
  process_step2_desc: 'نبني أنظمة تصميم متكاملة عبر Figma ونختبر رحلة المستخدم بدقة لضمان سهولة الاستخدام قبل كتابة أي كود.',
  process_step3_title: 'التطوير البرمجي بنظام Agile',
  process_step3_desc: 'دورات تطوير سريعة تركز على بناء واجهات تفاعلية وخدمات برمجية فائقة السرعة وفق المعمارية النظيفة.',
  process_step4_title: 'اختبارات الجودة الصارمة والأمان',
  process_step4_desc: 'اختبارات وظيفية وشاملة واختبارات ضغط وتحميل، بالتوازي مع تعزيز الأمان ضد ثغرات OWASP والتحقق من الهوية.',
  process_step5_title: 'النشر الآلي CI/CD والدعم المستمر',
  process_step5_desc: 'نشر مؤتمت بالكامل دون انقطاع الخدمة مع مراقبة حية للأداء ودعم تشغيلي استباقي.',

  // Home Portfolio Preview & Testimonials
  portfolio_preview_tag: 'نماذج من إنجازاتنا',
  portfolio_preview_title: 'مشاريع حية وأنظمة في بيئة العمل',
  portfolio_preview_desc: 'استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.',
  portfolio_view_all: 'عرض كافة دراسات الحالة',
  testimonials_tag: 'آراء عملائنا',
  testimonials_title: 'ماذا يقول شركاؤنا في النجاح',

  // Global CTA Banner
  cta_banner_title: 'جاهز تبدأ مشروعك وتكبر في السوق بثقة؟',
  cta_banner_sub: 'شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.',
  cta_banner_btn: 'ابدأ مشروعك الآن',

  // Services Page
  services_page_tag: 'مجالات الهندسة المتخصصة',
  services_page_title: 'خدمات هندسة البرمجيات المتكاملة',
  services_page_sub: 'نختص في خمسة مجالات هندسية رئيسية، مقدمين العمق المعماري، والأمان الصارم، وتجربة المستخدم الحديثة التي تضمن تفوق عملك.',
  services_core_deliverables: 'المخرجات والقدرات الأساسية:',
  services_key_stack: 'التقنيات المستخدمة:',
  services_arch_focus: 'التركيز المعماري',
  services_inquire_btn: 'طلب هذه الخدمة',
  services_request_service: 'طلب هذه الخدمة',
  services_request_quote: 'طلب عرض سعر فني',
  services_direct_form_title: 'طلب خدمة ومواصفات مشروع مباشرة',
  services_direct_form_sub: 'حدد الخدمة المطلوبة، واكتب متطلباتك وسنزودك بمخطط معماري هندسي وتقدير زمني وفني متكامل خلال 24 ساعة.',
  services_form_service_label: 'الخدمة المطلوبة',
  services_form_name_label: 'الاسم الكامل',
  services_form_name_placeholder: 'مثال: محمد أحمد / سارة إبراهيم',
  services_form_email_label: 'البريد الإلكتروني',
  services_form_email_placeholder: 'name@company.com',
  services_form_phone_label: 'رقم الهاتف / واتساب',
  services_form_phone_placeholder: '01000000000',
  services_form_desc_label: 'وصف المشروع والمتطلبات التفصيلية',
  services_form_desc_placeholder: 'وضح طبيعة عملك، والأنظمة المطلوبة، والمنصة المستهدفة، والإطار الزمني المفضل...',
  services_form_submit_btn: 'إرسال طلب الخدمة',
  services_form_submitting: 'جاري إرسال المتطلبات الفنية...',
  services_form_success_title: 'تم استلام طلب الخدمة بنجاح',
  services_form_success_desc: 'تم تسجيل طلبك في قائمة المشاريع الهندسية المركزية. سيقوم الشركاء المؤسسون بمراجعة المتطلبات والتواصل معك مباشرة.',
  services_form_another_btn: 'تقديم طلب خدمة إضافي',
  services_erp_suite_title: 'منظومة أنظمة إدارة المؤسسات والشركات (ERP) المتكاملة',
  services_erp_suite_sub: 'معمارية برمجية معيارية موحدة تغطي نقاط البيع، المحاسبة العامة، المخازن، سلاسل الإمداد، وإدارة الموارد البشرية.',
  services_highlights_title: 'أبرز القدرات والميزات المعمارية',

  // Contact Page
  contact_page_tag: 'قنوات التواصل المباشر',
  contact_page_title: 'تواصل مباشرة مع فريقنا الهندسي',
  contact_page_sub: 'سواء كنت تواجه تحدياً تقنياً محدداً أو ترغب في مناقشة مخطط معماري لمشروعك، فريقنا جاهز لمساعدتك.',
  contact_direct_channels: 'قنوات الاتصال المباشرة',
  contact_direct_desc: 'تتم مراجعة جميع الاستفسارات والطلبات مباشرة من قِبل مهندسينا المؤسسين خلال 24 ساعة عمل.',
  contact_official_inquiries: 'الاستفسارات الرسمية',
  contact_whatsapp_direct: 'محادثة واتساب مباشرة',
  contact_operating_hours: 'أوقات العمل الرسمية',
  contact_operating_val: 'الأحد – الخميس، 09:00 – 20:00 بتوقيت القاهرة',
  contact_consultation_badge: 'المكتب الهندسي المباشر',
  contact_consultation_title: 'استشارة هندسية وتقنية مجانية',
  contact_consultation_desc: 'تحدث مباشرة مع القيادة التقنية للشركة. تواصل عبر واتساب لمحادثة فورية أو راسلنا عبر البريد الإلكتروني.',
  contact_whatsapp_btn: 'تواصل معنا عبر واتساب',
  contact_email_btn: 'راسلنا عبر البريد الإلكتروني',
  contact_builder_badge: 'المسار الموصى به',
  contact_builder_title: 'هل لديك متطلبات مفصلة لمشروعك؟',
  contact_builder_desc: 'استخدم نموذج طلب المشروع التفاعلي لاختيار الخدمة المطلوبة وتحديد متطلباتك التقنية والحصول على خطة تنفيذية خلال 24 ساعة.',
  contact_builder_btn: 'فتح منشئ المشاريع التفاعلي',
  contact_form_title: 'أرسل استفسارك الرسمي',
  contact_form_desc: 'يرجى ملء النموذج أدناه وسيقوم فريقنا الهندسي بالرد عليك بملاحظات معمارية دقيقة.',
  contact_full_name: 'الاسم الكامل',
  contact_email: 'البريد الإلكتروني للعمل',
  contact_phone: 'رقم الهاتف (اختياري)',
  contact_phone_hint: 'مثال: \u2066+20 100 000 0000\u2069',
  contact_subject: 'الموضوع / نطاق المشروع',
  contact_message: 'تفاصيل المشروع / الرسالة',
  contact_send_btn: 'إرسال الاستفسار',
  contact_sending: 'جاري الإرسال...',
  contact_success_title: 'تم إرسال رسالتك بنجاح',
  contact_success_desc: 'شكراً لتواصلك مع إنفوكس (INVOX). تم توجيه رسالتك مباشرة لمهندسينا وسنتواصل معك في أقرب وقت.',
  contact_send_another: 'إرسال رسالة أخرى',

  // Projects Page
  projects_page_tag: 'دراسات الحالة والمشاريع المنجزة',
  projects_page_title: 'معرض المشاريع والأنظمة المنفذة',
  projects_page_sub: 'استكشف أحدث مشاريعنا المطبقة في بيئات الإنتاج الحقيقية عبر تطبيقات الويب، وأنظمة ERP، والمنصات السحابية، والذكاء الاصطناعي.',
  projects_filter_all: 'كافة المشاريع',
  projects_filter_web: 'تطبيقات الويب',
  projects_filter_mobile: 'تطبيقات الهواتف',
  projects_filter_ai: 'حلول الذكاء الاصطناعي',
  projects_filter_saas: 'منصات SaaS',
  projects_filter_erp: 'أنظمة ERP والأعمال',
  projects_view_study: 'تفاصيل المشروع',
  projects_visit_website: 'زيارة الموقع',
  projects_loading: 'جاري تحميل المشاريع...',
  projects_empty_title: 'لم يتم العثور على مشاريع',
  projects_empty_desc: 'لا توجد مشاريع منشورة حالياً تحت هذا التصنيف.',
  projects_retry: 'إعادة المحاولة',

  // Project Detail Page
  detail_back: 'العودة للمشاريع',
  detail_overview: 'نظرة عامة على المشروع',
  detail_challenge: 'سياق وخلفية المشروع',
  detail_solution: 'الحل والقيمة المضافة',
  detail_tech_used: 'أبرز مميزات المشروع',
  detail_results: 'النتائج المحققة',
  detail_live_url: 'زيارة الموقع',
  detail_cta_title: 'هل لديك مشروع أو تحدٍ تقني مماثل؟',
  detail_cta_desc: 'دعنا نبني لك حلاً مخصصاً يتناسب بدقة مع متطلبات الأداء العالي والتوسع والعمليات لديك.',
  detail_cta_btn: 'ابدأ مشروعك الآن',

  // Project Builder
  builder_page_tag: 'طلب مشروع جديد',
  builder_page_title: 'ابدأ مشروعك البرمجي',
  builder_page_sub: 'شاركنا أهدافك التقنية ومتطلبات نظامك. سيقوم فريقنا الهندسي بمراجعة مشروعك والتواصل معك خلال 24 ساعة.',
  builder_step: 'الخطوة',
  builder_of: 'من',
  builder_step1_name: 'النوع',
  builder_step2_name: 'النطاق',
  builder_step3_name: 'التعقيد',
  builder_step4_name: 'الميزات',
  builder_step5_name: 'التفاصيل',
  builder_step6_name: 'التواصل',
  builder_step1_title: 'اختر نوع المشروع',
  builder_step1_desc: 'حدد النمط المعماري الأساسي الذي يتوافق مع رؤية نظامك البرمجي.',
  builder_step2_title: 'حدد نطاق المشروع',
  builder_step2_desc: 'اختر السعة التشغيلية ومرحلة الإطلاق المستهدفة.',
  builder_step3_title: 'حدد مستوى التعقيد التقني',
  builder_step3_desc: 'اختر درجة التطور المعماري ومستوى التزامن المطلوب.',
  builder_step4_title: 'حدد الميزات والقدرات الأساسية',
  builder_step4_desc: 'اختر الوحدات والاندماجات المعمارية المحددة المطلوبة لمنصتك.',
  builder_step5_title: 'وصف وسياق المشروع',
  builder_step5_desc: 'شارك أي متطلبات خاصة بالمجال، أو الفئات المستهدفة، أو الأنظمة الحالية المراد الربط معها.',
  builder_step6_title: 'بيانات التواصل معك',
  builder_step6_desc: 'أدخل معلومات الاتصال لنتمكن من تزويدك بالمخطط المعماري وتقدير العمل.',
  builder_btn_back: 'الخطوة السابقة',
  builder_btn_next: 'متابعة',
  builder_btn_submit: 'إرسال طلب المشروع',
  builder_submitting: 'جاري إرسال الطلب...',
  builder_conf_tag: 'تم استلام طلبك بنجاح',
  builder_conf_title: 'شكراً لاختيارك إنفوكس (INVOX)',
  builder_conf_desc: 'تم استلام وتسجيل طلب مشروعك بأمان وإسناده مباشرة إلى الشركاء الهندسيين المؤسسين. سنراجع متطلباتك ونتواصل معك خلال 24 ساعة.',
  builder_conf_ref_label: 'الرمز المرجعي الرسمي:',
  builder_conf_ref_hint: 'يرجى الاحتفاظ بهذا الرقم المرجعي لجميع المتابعات المباشرة مع فريقنا الهندسي.',
  builder_conf_summ_title: 'ملخص طلب المشروع',
  builder_conf_home_btn: 'العودة للرئيسية',
  builder_conf_another_btn: 'إرسال طلب آخر',
  builder_services_heading: 'اختر الخدمة المطلوبة',
  builder_services_sub: 'اختر الخدمة التي تناسب مشروعك بشكل أفضل. إذا لم تجد ما تبحث عنه، اختر "خدمات أخرى" وأخبرنا بالمزيد.',
  builder_other_service_label: 'حدد الخدمة المطلوبة (اختياري)',
  builder_other_service_hint: 'صف الخدمة التي تحتاجها، مثل تصميم واجهات، صفحات هبوط، تصميم جرافيك، أتمتة، إلخ.',
  builder_other_service_placeholder: 'صف الخدمة التي تبحث عنها...',

  // Footer
  footer_desc: 'إنفوكس (INVOX) هي شركة تطوير برمجيات تركز على الهندسة المتقدمة. نبني حلولاً رقمية قابلة للتوسع وآمنة ومبتكرة تصنع فارقاً حقيقياً في نمو أعمالك.',
  footer_ready_prod: 'جاهز لبيئة الإنتاج',
  footer_enterprise_grade: 'معايير مؤسسية رائدة',
  footer_our_services: 'خدماتنا',
  footer_navigation: 'روابط سريعة',
  footer_direct_inquiries: 'الاستفسارات المباشرة',
  footer_direct_desc: 'تواصل مباشرة مع فريق الهندسة والاستراتيجية لدينا للحصول على استشارة فنية:',
  footer_rights: 'شركة إنفوكس (INVOX) للبرمجيات. جميع الحقوق محفوظة.',
  footer_tech_stack: 'حلول برمجية مؤسسية متكاملة'
};

@Injectable({
  providedIn: 'root'
})
export class LocalizationService {
  private readonly STORAGE_KEY = 'invox_lang';

  readonly currentLang = signal<Language>(this.getInitialLanguage());
  readonly isRtl = computed(() => this.currentLang() === 'ar');
  readonly currentTranslations = computed<Translations>(() => {
    return this.currentLang() === 'ar' ? TRANSLATIONS_AR : TRANSLATIONS_EN;
  });

  constructor() {
    // Synchronize HTML lang and dir attributes whenever language changes
    effect(() => {
      const lang = this.currentLang();
      if (typeof document !== 'undefined') {
        document.documentElement.lang = lang;
        document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
      }
    });
  }

  setLanguage(lang: Language): void {
    if (this.currentLang() === lang) return;
    this.currentLang.set(lang);
    try {
      localStorage.setItem(this.STORAGE_KEY, lang);
    } catch {
      // Storage unavailable fallback
    }
  }

  toggleLanguage(): void {
    const nextLang = this.currentLang() === 'en' ? 'ar' : 'en';
    this.setLanguage(nextLang);
  }

  t(key: keyof Translations): string;
  t(): Translations;
  t(key?: keyof Translations): string | Translations {
    if (key) {
      return this.currentTranslations()[key] ?? '';
    }
    return this.currentTranslations();
  }

  private getInitialLanguage(): Language {
    try {
      const stored = localStorage.getItem(this.STORAGE_KEY) as Language;
      if (stored === 'en' || stored === 'ar') {
        return stored;
      }
    } catch {
      // Storage unavailable fallback
    }

    if (typeof navigator !== 'undefined' && navigator.language?.startsWith('ar')) {
      return 'ar';
    }

    return 'en';
  }
}
