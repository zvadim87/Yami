# Workflow: Feature & Fix
1. **Analyze**: Check `domain.md` for schema changes.
2. **Plan**: Describe logic in 3-5 bullet points before coding.
3. **Contract**: Update POCO classes in `src/Yami/Models` first.
4. **Implement**: Write provider-specific SQL in `Providers/`.
5. **Review**: Check for SQL injection risks and `.NET Standard 2.0` breaks.
