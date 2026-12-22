using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Business
{
    public class MemberManager
    {
        private readonly IBaseRepository<Member> _memberRepo;

        public MemberManager()
        {
            _memberRepo = new MemberRepository();
        }

        public List<Member> GetAll() => _memberRepo.GetAll();
        public Member GetById(int id) => _memberRepo.GetById(id);

        public void Add(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.Email) || !member.Email.Contains("@"))
                throw new Exception("Düzgün e-poçt ünvanı daxil edin.");

            // E-poçt unikallığını kod tərəfdən də yoxlayaq
            if (_memberRepo.GetAll().Any(m => m.Email.ToLower() == member.Email.ToLower()))
                throw new Exception("Bu e-poçt ünvanı artıq qeydiyyatdan keçib.");

            _memberRepo.Add(member);
        }

        public void Update(Member member) => _memberRepo.Update(member);
        public void Delete(int id) => _memberRepo.Delete(id);
    }
}