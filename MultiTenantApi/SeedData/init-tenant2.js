// MongoDB initialization script for tenant2
db = db.getSiblingDB('tenant2_db');

// Drop existing documents collection if it exists
db.documents.drop();

// Insert seed data
db.documents.insertMany([
  { "name": "Tenant-2 User Manual v2.0" },
  { "name": "Tenant-2 Technical Specification" },
  { "name": "Tenant-2 Installation Guide" },
  { "name": "Tenant-2 API Documentation" },
  { "name": "Tenant-2 Troubleshooting Guide" },
  { "name": "Tenant-2 Release Notes v1.0" },
  { "name": "Tenant-2 Database Schema" },
  { "name": "Tenant-2 Security Policy" },
  { "name": "Tenant-2 Performance Report" },
  { "name": "Tenant-2 Meeting Minutes - Q4 Planning" },
  { "name": "Tenant-2 Project Roadmap" },
  { "name": "Tenant-2 Code Review Checklist" },
  { "name": "Tenant-2 Deployment Instructions" },
  { "name": "Tenant-2 System Requirements" },
  { "name": "Tenant-2 Backup Procedures" }
]);

print("Tenant2 seed data loaded successfully");